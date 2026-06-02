using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UniVRM10;

[RequireComponent(typeof(Vrm10Instance))]
public class AnnaSimpleController : MonoBehaviour
{
    public int serverPort = 19192;
    public bool verboseLogging = true;

    public float intensity = 1.0f;
    public float transitionTime = 0.3f;

    public Animator avatarAnimator;
    
    public float blinkInterval = 3.5f;
    public float blinkVariation = 2.0f;
    public float swayAmount = 0.5f;
    public float swaySpeed = 0.8f;

    private Vrm10Instance vrmInstance;
    private Vrm10RuntimeExpression runtimeExpression;

    private float transitionStartTime;
    private bool isTransitioning = false;
    private ExpressionKey targetKey = ExpressionKey.Neutral;
    private float targetWeight = 0f;

    private Coroutine currentAnimationCoroutine;
    private Coroutine currentPresetCoroutine;
    private Coroutine currentMovementCoroutine;
    private ProceduralAvatarController proceduralController;
    private List<string> presetAnimationNames = new List<string>();
    private List<string> loopAnimationNames = new List<string>();
    private string currentLoopAnimation = "idle_loop";
    
    private Coroutine blinkCoroutine;
    private Coroutine swayCoroutine;
    private bool enableBlink = true;
    private bool enableSway = true;

    private AgentAnimations agentAnimations;

    private bool wasProceduralAnimating = false;

    private static readonly ExpressionKey[] EmotionPresets = {
        ExpressionKey.Happy,
        ExpressionKey.Angry,
        ExpressionKey.Sad,
        ExpressionKey.Surprised,
        ExpressionKey.Relaxed,
        ExpressionKey.Neutral
    };

    private SimpleWebSocketServer wsServer;
    private Queue<Action> mainThreadActions = new Queue<Action>();
    private object actionLock = new object();

    void Awake() => Application.runInBackground = true;

    void Start()
    {
        vrmInstance = GetComponent<Vrm10Instance>();
        if (vrmInstance == null)
        {
            Debug.LogError("[Anna] No Vrm10Instance found on GameObject: " + gameObject.name);
            enabled = false;
            return;
        }

        runtimeExpression = vrmInstance.Runtime.Expression;

        if (avatarAnimator == null)
        {
            avatarAnimator = GetComponent<Animator>();
            if (avatarAnimator == null)
            {
                avatarAnimator = GetComponentInChildren<Animator>();
                if (avatarAnimator != null)
                    Debug.Log($"[Anna] Found Animator in child: {avatarAnimator.gameObject.name}");
            }
        }
        
        if (avatarAnimator != null)
        {
            Debug.Log($"[Anna] Animator found on: {avatarAnimator.gameObject.name}");
            if (avatarAnimator.avatar != null)
            {
                Debug.Log($"[Anna] Avatar: {avatarAnimator.avatar.name}, IsHuman: {avatarAnimator.avatar.isHuman}, IsValid: {avatarAnimator.avatar.isValid}");
                if (avatarAnimator.avatar.isHuman)
                    Debug.Log("[Anna] Procedural animations READY!");
                else
                    Debug.LogWarning("[Anna] Avatar is not Humanoid - procedural animations will not work");
            }
            else
                Debug.LogWarning("[Anna] Animator.avatar is NULL - assign humanoid avatar in Inspector");
                
            ExtractPresetAnimations();
        }
        else
        {
            Debug.LogError($"[Anna] No Animator component found on '{gameObject.name}' or its children!");
            Debug.LogError("[Anna] REQUIRED: Add Animator component to the GameObject with AnnaSimpleController script");
        }

        proceduralController = gameObject.AddComponent<ProceduralAvatarController>();
        proceduralController.Initialize(avatarAnimator);
        agentAnimations = gameObject.AddComponent<AgentAnimations>();
        agentAnimations.Initialize(avatarAnimator);
        StartCoroutine(ApplyIdlePoseAfterVRMLoad());

        wsServer = new SimpleWebSocketServer(serverPort);
        wsServer.OnMessage += OnMessageReceived;
        wsServer.Start();
        
        blinkCoroutine = StartCoroutine(ContinuousBlink());
        swayCoroutine = StartCoroutine(ContinuousSway());

        Debug.Log($"[Anna] READY -> ws://127.0.0.1:{serverPort}");
        Debug.Log($"[Anna] Preset animations: {presetAnimationNames.Count} loaded");
        Debug.Log($"[Anna] Loop animations: {loopAnimationNames.Count} loaded");
        Debug.Log($"[Anna] Default loop: {currentLoopAnimation}");
        Debug.Log("[Anna] Continuous blink and sway started");
        
        if (loopAnimationNames.Contains(currentLoopAnimation))
        {
            avatarAnimator.Play(currentLoopAnimation, 0, 0f);
            Debug.Log($"[Anna] Started default loop: {currentLoopAnimation}");
        }
    }

    private void ExtractPresetAnimations()
    {
        if (avatarAnimator == null || avatarAnimator.runtimeAnimatorController == null)
            return;

        presetAnimationNames.Clear();
        loopAnimationNames.Clear();
        RuntimeAnimatorController controller = avatarAnimator.runtimeAnimatorController;
        AnimationClip[] clips = controller.animationClips;
        
        foreach (AnimationClip clip in clips)
        {
            string clipName = clip.name.ToLower().Replace(" ", "_");
            if (!presetAnimationNames.Contains(clipName))
            {
                presetAnimationNames.Add(clipName);
                
                if (clipName.EndsWith("_loop"))
                {
                    loopAnimationNames.Add(clipName);
                }
            }
        }
        
        presetAnimationNames.Sort();
        loopAnimationNames.Sort();
        Debug.Log($"[Anna] Extracted {presetAnimationNames.Count} preset animations from Animator");
        Debug.Log($"[Anna] Found {loopAnimationNames.Count} loop animations");
    }

    private IEnumerator ApplyIdlePoseAfterVRMLoad()
    {
        yield return new WaitForSeconds(0.5f);
        if (proceduralController != null)
        {
            proceduralController.ApplyNaturalIdlePose();
            Debug.Log("[Anna] Natural idle pose applied");
        }
    }

    void OnDestroy()
    {
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        if (swayCoroutine != null) StopCoroutine(swayCoroutine);
        if (currentPresetCoroutine != null) StopCoroutine(currentPresetCoroutine);
        if (currentMovementCoroutine != null) StopCoroutine(currentMovementCoroutine);
        wsServer?.Stop();
    }

void Update()
{
    lock (actionLock)
    {
        while (mainThreadActions.Count > 0)
        {
            var action = mainThreadActions.Dequeue();
            action?.Invoke();
        }
    }

    bool isProceduralAnimating =
        (agentAnimations != null && agentAnimations.IsAnimating) ||
        (proceduralController != null && (proceduralController.IsAnimating || proceduralController.IsPaused));

    if (avatarAnimator != null)
    {
        if (isProceduralAnimating && !wasProceduralAnimating)
        {
            avatarAnimator.enabled = false;
            if (verboseLogging)
                Debug.Log("[Esther] Animator disabled for procedural animation");
        }
        else if (!isProceduralAnimating && wasProceduralAnimating)
        {
            avatarAnimator.enabled = true;
            if (loopAnimationNames.Contains(currentLoopAnimation))
                avatarAnimator.CrossFade(currentLoopAnimation, 0.25f, 0);
            if (verboseLogging)
                Debug.Log($"[Esther] Animator restored, returning to: {currentLoopAnimation}");
        }
    }

    wasProceduralAnimating = isProceduralAnimating;

    if (isTransitioning) SmoothTransition();
}

    private void QueueOnMainThread(Action action)
    {
        lock (actionLock)
        {
            mainThreadActions.Enqueue(action);
        }
    }

    private void SetEmotion(ExpressionKey key, float weight)
    {
        targetKey = key;
        targetWeight = weight;
        transitionStartTime = Time.time;
        isTransitioning = true;
        if (verboseLogging)
            Debug.Log($"[Anna] -> {key} ({weight:F2})");
    }

    private void SmoothTransition()
    {
        float t = Mathf.Clamp01((Time.time - transitionStartTime) / transitionTime);
        float smooth = Mathf.SmoothStep(0f, 1f, t);
        foreach (var k in EmotionPresets)
            runtimeExpression.SetWeight(k, 0f);
        runtimeExpression.SetWeight(targetKey, smooth * targetWeight);
        if (t >= 1f) isTransitioning = false;
    }

    private IEnumerator ContinuousBlink()
    {
        while (true)
        {
            float waitTime = blinkInterval + UnityEngine.Random.Range(-blinkVariation, blinkVariation);
            waitTime = Mathf.Max(0.5f, waitTime);
            yield return new WaitForSeconds(waitTime);
            
            if (enableBlink && runtimeExpression != null)
            {
                float halfBlink = 0.08f;
                float elapsed = 0f;
                
                while (elapsed < halfBlink)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / halfBlink;
                    runtimeExpression.SetWeight(ExpressionKey.Blink, t);
                    yield return null;
                }
                
                runtimeExpression.SetWeight(ExpressionKey.Blink, 1f);
                
                elapsed = 0f;
                while (elapsed < halfBlink)
                {
                    elapsed += Time.deltaTime;
                    float t = 1f - (elapsed / halfBlink);
                    runtimeExpression.SetWeight(ExpressionKey.Blink, t);
                    yield return null;
                }
                
                runtimeExpression.SetWeight(ExpressionKey.Blink, 0f);
            }
        }
    }

    private IEnumerator ContinuousSway()
    {
        Transform spine = null;
        Transform chest = null;
        Transform neck = null;
        
        if (avatarAnimator != null && avatarAnimator.avatar != null && avatarAnimator.avatar.isHuman)
        {
            spine = avatarAnimator.GetBoneTransform(HumanBodyBones.Spine);
            chest = avatarAnimator.GetBoneTransform(HumanBodyBones.Chest);
            neck = avatarAnimator.GetBoneTransform(HumanBodyBones.Neck);
        }
        
        if (spine == null && chest == null && neck == null)
        {
            Debug.LogWarning("[Anna] No spine/chest/neck bones found for sway");
            yield break;
        }
        
        Quaternion baseSpine = spine != null ? spine.localRotation : Quaternion.identity;
        Quaternion baseChest = chest != null ? chest.localRotation : Quaternion.identity;
        Quaternion baseNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        float time = 0f;
        
        while (true)
        {
            if (enableSway && !proceduralController.IsPaused && (agentAnimations == null || !agentAnimations.IsAnimating))
            {
                time += Time.deltaTime * swaySpeed;
                
                float swayX = Mathf.Sin(time * 0.7f) * swayAmount * 0.8f;
                float swayY = Mathf.Sin(time * 0.5f) * swayAmount * 0.6f;
                float swayZ = Mathf.Cos(time * 0.6f) * swayAmount * 1.0f;
                
                if (spine != null)
                {
                    Quaternion swayRot = Quaternion.Euler(swayX * 0.4f, swayY * 0.3f, swayZ * 0.3f);
                    spine.localRotation = baseSpine * swayRot;
                }
                
                if (chest != null)
                {
                    Quaternion swayRot = Quaternion.Euler(swayX * 0.3f, swayY * 0.2f, swayZ * 0.2f);
                    chest.localRotation = baseChest * swayRot;
                }
                
                if (neck != null)
                {
                    Quaternion swayRot = Quaternion.Euler(swayX * 0.2f, swayY * 0.15f, swayZ * 0.15f);
                    neck.localRotation = baseNeck * swayRot;
                }
            }
            
            yield return null;
        }
    }

    private void OnMessageReceived(string message, SimpleWebSocketServer.Client client)
    {
        try
        {
            var cmd = JsonUtility.FromJson<WebSocketCommand>(message);
            if (cmd == null || string.IsNullOrEmpty(cmd.type)) return;

            if (cmd.type == "health")
            {
                string emotions = "\"happy\",\"angry\",\"sad\",\"surprised\",\"relaxed\",\"neutral\"";
                string gestures = "\"wave\",\"point\",\"reach\",\"nod\",\"shake_head\",\"bow\",\"shrug\",\"think\"";
                string presets = string.Join(",", presetAnimationNames.Select(p => $"\"{p}\""));
                string loops = string.Join(",", loopAnimationNames.Select(l => $"\"{l}\""));
                string response = $"{{\"status\":\"success\",\"avatarName\":\"Anna\",\"vrmConnected\":true,\"emotions\":[{emotions}],\"gestures\":[{gestures}],\"presetAnimations\":[{presets}],\"loopAnimations\":[{loops}],\"currentLoop\":\"{currentLoopAnimation}\",\"isAnimating\":{proceduralController.IsAnimating.ToString().ToLower()}}}";
                client.Send(response);
            }
            else if (cmd.type == "speech_start")
{
    float duration = cmd.duration;
    QueueOnMainThread(() =>
    {
        if (enableBlink && blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);
        StartCoroutine(AnimateLipSync(duration));
        blinkCoroutine = StartCoroutine(ContinuousBlink());
    });
    client.Send("{\"status\":\"success\"}");
}
else if (cmd.type == "speech_end")
{
    QueueOnMainThread(() =>
    {
        if (runtimeExpression != null)
        {
            runtimeExpression.SetWeight(ExpressionKey.Aa, 0f);
            runtimeExpression.SetWeight(ExpressionKey.Ih, 0f);
            runtimeExpression.SetWeight(ExpressionKey.Ou, 0f);
        }
    });
    client.Send("{\"status\":\"success\"}");
}
            else if (cmd.type == "emotion")
            {
                float i = cmd.intensity > 0 ? cmd.intensity : intensity;
                string emotion = cmd.value.ToLower();
                QueueOnMainThread(() =>
                {
                    switch (emotion)
                    {
                        case "happy":     SetEmotion(ExpressionKey.Happy, i); break;
                        case "angry":     SetEmotion(ExpressionKey.Angry, i); break;
                        case "sad":       SetEmotion(ExpressionKey.Sad, i); break;
                        case "surprised": SetEmotion(ExpressionKey.Surprised, i); break;
                        case "relaxed":   SetEmotion(ExpressionKey.Relaxed, i); break;
                        case "neutral":   SetEmotion(ExpressionKey.Neutral, 1f); break;
                    }
                });
                client.Send("{\"status\":\"success\"}");
            }
            else if (cmd.type == "gesture")
            {
                string gestureCmd = cmd.value.ToLower();
                string target = cmd.target;
                QueueOnMainThread(() =>
                {
                    bool success = false;
                    
                    string[] annaAnimations = new string[] { 
                        "wave", "nod", "shake_head", "head_shake", "bow", "shrug",
                        "jump", "dance", "laugh", "swing", "stretch", "yay", 
                        "taunt", "scare", "refuse", "snap", "being_cocky", "angry_idle"
                    };
                    
                    if (System.Array.IndexOf(annaAnimations, gestureCmd) >= 0)
                    {
                        success = ExecuteProceduralAnimation(gestureCmd);
                    }
                    else
                    {
                        success = ExecuteGesture(gestureCmd, target);
                    }
                    
                    if (success)
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Unknown gesture or already animating\"}");
                });
            }
            else if (cmd.type == "preset")
            {
                string presetName = cmd.value.ToLower().Replace(" ", "_");
                QueueOnMainThread(() =>
                {
                    if (ExecutePresetAnimation(presetName))
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Unknown preset animation or animator not ready\"}");
                });
            }
            else if (cmd.type == "goto_location")
            {
                float x = cmd.x;
                float y = cmd.y;
                float z = cmd.z;
                QueueOnMainThread(() =>
                {
                    if (ExecuteGotoLocation(x, y, z))
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Movement failed or already animating\"}");
                });
            }
            else if (cmd.type == "move_direction")
            {
                string dir = cmd.direction.ToLower();
                float dist = cmd.distance;
                QueueOnMainThread(() =>
                {
                    if (ExecuteMoveDirection(dir, dist, 1.5f))
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Movement failed or already animating\"}");
                });
            }
            else if (cmd.type == "walk_direction")
            {
                string dir = cmd.direction.ToLower();
                float dist = cmd.distance;
                QueueOnMainThread(() =>
                {
                    if (ExecuteMoveDirection(dir, dist, 1.0f))
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Movement failed or already animating\"}");
                });
            }
            else if (cmd.type == "run_direction")
            {
                string dir = cmd.direction.ToLower();
                float dist = cmd.distance;
                QueueOnMainThread(() =>
                {
                    if (ExecuteMoveDirection(dir, dist, 3.0f))
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Movement failed or already animating\"}");
                });
            }
            else if (cmd.type == "face_direction")
            {
                string dir = cmd.direction.ToLower();
                QueueOnMainThread(() =>
                {
                    if (ExecuteFaceDirection(dir))
                        client.Send("{\"status\":\"success\"}");
                    else
                        client.Send("{\"status\":\"error\",\"message\":\"Face direction failed\"}");
                });
            }
            else if (cmd.type == "stop_movement")
            {
                QueueOnMainThread(() =>
                {
                    ExecuteStopMovement();
                    client.Send("{\"status\":\"success\"}");
                });
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[Anna] Error processing message: {e.Message}");
        }
    }

    private bool ExecuteGesture(string gestureName, string target)
    {
        if (proceduralController == null || proceduralController.IsAnimating)
            return false;

        Dictionary<string, object> parameters = new Dictionary<string, object>();
        if (!string.IsNullOrEmpty(target))
            parameters["target"] = target;

        string command = $"gesture.{gestureName}";
        
        currentAnimationCoroutine = proceduralController.ExecuteCommand(command, parameters);
        
        if (currentAnimationCoroutine != null)
        {
            if (verboseLogging)
                Debug.Log($"[Anna] Gesture: {gestureName}" + (string.IsNullOrEmpty(target) ? "" : $" (target: {target})"));
            return true;
        }

        return false;
    }

    private bool ExecutePresetAnimation(string presetName)
    {
        if (avatarAnimator == null)
            return false;

        if (!presetAnimationNames.Contains(presetName))
        {
            Debug.LogWarning($"[Anna] Preset animation not found: {presetName}");
            return false;
        }

        bool isLoop = presetName.EndsWith("_loop");
        
        if (isLoop)
        {
            if (currentPresetCoroutine != null)
            {
                StopCoroutine(currentPresetCoroutine);
                currentPresetCoroutine = null;
                if (verboseLogging)
                    Debug.Log("[Anna] Stopped previous preset animation coroutine");
            }
            
            currentLoopAnimation = presetName;
            avatarAnimator.CrossFade(presetName, 0.3f, 0);
            if (verboseLogging)
                Debug.Log($"[Anna] Loop animation: {presetName} (now default, crossfading)");
        }
        else
        {
            if (currentPresetCoroutine != null)
            {
                StopCoroutine(currentPresetCoroutine);
                currentPresetCoroutine = null;
                if (verboseLogging)
                    Debug.Log("[Anna] Stopped previous preset animation coroutine to start new one");
            }
            
            currentPresetCoroutine = StartCoroutine(PlayAnimationWithLoopReturn(presetName));
            if (verboseLogging)
                Debug.Log($"[Anna] Preset animation: {presetName} (will return to {currentLoopAnimation})");
        }
        
        return true;
    }

private bool ExecuteProceduralAnimation(string animationName)
{
    if (proceduralController == null || proceduralController.IsAnimating)
        return false;
    if (agentAnimations == null)
    {
        Debug.LogWarning($"[Esther] AgentAnimations not initialized for: {animationName}");
        return false;
    }
    currentAnimationCoroutine = agentAnimations.PlayAnimation(animationName, intensity);
    if (currentAnimationCoroutine != null)
    {
        if (verboseLogging)
            Debug.Log($"[Esther] Procedural animation: {animationName} (intensity: {intensity})");
        return true;
    }
    return false;
}

    private bool ExecuteGotoLocation(float x, float y, float z)
    {
        if (proceduralController == null || proceduralController.IsAnimating)
            return false;

        if (currentMovementCoroutine != null)
        {
            StopCoroutine(currentMovementCoroutine);
            currentMovementCoroutine = null;
        }

        currentMovementCoroutine = StartCoroutine(MoveToLocation(new Vector3(x, y, z)));
        if (verboseLogging)
            Debug.Log($"[Anna] Moving to location: ({x}, {y}, {z})");
        return true;
    }

    private bool ExecuteMoveDirection(string direction, float distance, float speed)
    {
        if (proceduralController == null || proceduralController.IsAnimating)
            return false;

        if (currentMovementCoroutine != null)
        {
            StopCoroutine(currentMovementCoroutine);
            currentMovementCoroutine = null;
        }

        currentMovementCoroutine = StartCoroutine(MoveInDirection(direction, distance, speed));
        if (verboseLogging)
            Debug.Log($"[Anna] Moving {direction} {distance}m at {speed}m/s");
        return true;
    }

    private bool ExecuteFaceDirection(string direction)
    {
        Vector3 targetDir = Vector3.zero;
        switch (direction)
        {
            case "forward": targetDir = transform.forward; break;
            case "back": targetDir = -transform.forward; break;
            case "left": targetDir = -transform.right; break;
            case "right": targetDir = transform.right; break;
            default: return false;
        }

        if (currentMovementCoroutine != null)
        {
            StopCoroutine(currentMovementCoroutine);
            currentMovementCoroutine = null;
        }

        currentMovementCoroutine = StartCoroutine(RotateToDirection(targetDir));
        if (verboseLogging)
            Debug.Log($"[Anna] Facing {direction}");
        return true;
    }

    private void ExecuteStopMovement()
    {
        if (currentMovementCoroutine != null)
        {
            StopCoroutine(currentMovementCoroutine);
            currentMovementCoroutine = null;
            if (verboseLogging)
                Debug.Log("[Anna] Movement stopped");
        }
    }

    private IEnumerator MoveToLocation(Vector3 targetPos)
    {
        proceduralController.SetAnimating(true);
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        Vector3 direction = (targetPos - startPos).normalized;
        Quaternion targetRot = Quaternion.LookRotation(direction);
        float distance = Vector3.Distance(startPos, targetPos);
        float duration = distance / 1.5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.rotation = Quaternion.Slerp(startRot, targetRot, Mathf.Min(t * 3f, 1f));
            yield return null;
        }
        
        transform.position = targetPos;
        proceduralController.SetAnimating(false);
        currentMovementCoroutine = null;
    }

    private IEnumerator AnimateLipSync(float duration)
{
    if (runtimeExpression == null) yield break;

    float elapsed = 0f;
    float cycleSpeed = 8f;

    ExpressionKey[] lipShapes = {
        ExpressionKey.Aa,
        ExpressionKey.Ih,
        ExpressionKey.Ou
    };

    while (elapsed < duration)
    {
        float t = elapsed * cycleSpeed;
        float aa = Mathf.Abs(Mathf.Sin(t * 1.0f)) * intensity * 0.8f;
        float ih = Mathf.Abs(Mathf.Sin(t * 1.3f + 1f)) * intensity * 0.5f;
        float ou = Mathf.Abs(Mathf.Sin(t * 0.8f + 2f)) * intensity * 0.4f;

        // Normalize so weights don't stack above 1
        float total = aa + ih + ou;
        if (total > 1f) { aa /= total; ih /= total; ou /= total; }

        runtimeExpression.SetWeight(ExpressionKey.Aa, aa);
        runtimeExpression.SetWeight(ExpressionKey.Ih, ih);
        runtimeExpression.SetWeight(ExpressionKey.Ou, ou);

        elapsed += Time.deltaTime;
        yield return null;
    }

    runtimeExpression.SetWeight(ExpressionKey.Aa, 0f);
    runtimeExpression.SetWeight(ExpressionKey.Ih, 0f);
    runtimeExpression.SetWeight(ExpressionKey.Ou, 0f);
}

    private IEnumerator MoveInDirection(string direction, float distance, float speed)
    {
        proceduralController.SetAnimating(true);
        Vector3 moveDir = Vector3.zero;
        
        switch (direction)
        {
            case "forward": moveDir = transform.forward; break;
            case "back": moveDir = -transform.forward; break;
            case "left": moveDir = -transform.right; break;
            case "right": moveDir = transform.right; break;
        }
        
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + moveDir * distance;
        float duration = distance / speed;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        
        transform.position = targetPos;
        proceduralController.SetAnimating(false);
        currentMovementCoroutine = null;
    }

    private IEnumerator RotateToDirection(Vector3 direction)
    {
        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(direction);
        float duration = 0.5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        
        transform.rotation = targetRot;
        currentMovementCoroutine = null;
    }

    private IEnumerator PlayAnimationWithLoopReturn(string animationName)
    {
        avatarAnimator.CrossFade(animationName, 0.2f, 0);
        
        yield return new WaitForSeconds(0.2f);
        
        AnimatorStateInfo stateInfo = avatarAnimator.GetCurrentAnimatorStateInfo(0);
        float animationLength = stateInfo.length;
        
        yield return new WaitForSeconds(animationLength - 0.2f);
        
        if (loopAnimationNames.Contains(currentLoopAnimation))
        {
            avatarAnimator.CrossFade(currentLoopAnimation, 0.3f, 0);
            if (verboseLogging)
                Debug.Log($"[Anna] Returned to loop: {currentLoopAnimation}");
        }
        
        currentPresetCoroutine = null;
    }

    [Serializable]
    private class WebSocketCommand
    {
        public string type;
        public string value;
        public float intensity = 1f;
        public string target;
        public float x;
        public float y;
        public float z;
        public string direction;
        public float distance;
        public float duration;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProceduralAvatarController : MonoBehaviour
{
    private Animator avatarAnimator;
    private bool isAnimating = false;
    private bool isPaused = false;
    
    private Quaternion baseLeftUpperArm;
    private Quaternion baseRightUpperArm;
    private Quaternion baseLeftLowerArm;
    private Quaternion baseRightLowerArm;
    private Quaternion baseLeftHand;
    private Quaternion baseRightHand;
    private Quaternion baseSpine;
    private Quaternion baseHead;
    private Quaternion baseNeck;
    
    public void Initialize(Animator animator)
    {
        avatarAnimator = animator;
    }
    
    public bool IsAnimating => isAnimating;
    public bool IsPaused => isPaused;
    
    public void ApplyNaturalIdlePose()
    {
        Transform leftUpperArm = GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightUpperArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform leftLowerArm = GetBone(HumanBodyBones.LeftLowerArm);
        Transform rightLowerArm = GetBone(HumanBodyBones.RightLowerArm);
        Transform leftHand = GetBone(HumanBodyBones.LeftHand);
        Transform rightHand = GetBone(HumanBodyBones.RightHand);
        Transform spine = GetBone(HumanBodyBones.Spine);
        Transform head = GetBone(HumanBodyBones.Head);
        Transform neck = GetBone(HumanBodyBones.Neck);
        
        if (leftUpperArm != null)
            leftUpperArm.localRotation = Quaternion.Euler(0, 0, 75);
        if (rightUpperArm != null)
            rightUpperArm.localRotation = Quaternion.Euler(0, 0, -75);
        if (leftLowerArm != null)
            leftLowerArm.localRotation = Quaternion.Euler(0, 0, -10);
        if (rightLowerArm != null)
            rightLowerArm.localRotation = Quaternion.Euler(0, 0, 10);
        if (leftHand != null)
            leftHand.localRotation = Quaternion.Euler(5, 0, 5);
        if (rightHand != null)
            rightHand.localRotation = Quaternion.Euler(5, 0, -5);
        if (spine != null)
            spine.localRotation = Quaternion.Euler(-2, 0, 0);
        if (head != null)
            head.localRotation = Quaternion.Euler(2, 0, 0);
        
        baseLeftUpperArm = leftUpperArm != null ? leftUpperArm.localRotation : Quaternion.identity;
        baseRightUpperArm = rightUpperArm != null ? rightUpperArm.localRotation : Quaternion.identity;
        baseLeftLowerArm = leftLowerArm != null ? leftLowerArm.localRotation : Quaternion.identity;
        baseRightLowerArm = rightLowerArm != null ? rightLowerArm.localRotation : Quaternion.identity;
        baseLeftHand = leftHand != null ? leftHand.localRotation : Quaternion.identity;
        baseRightHand = rightHand != null ? rightHand.localRotation : Quaternion.identity;
        baseSpine = spine != null ? spine.localRotation : Quaternion.identity;
        baseHead = head != null ? head.localRotation : Quaternion.identity;
        baseNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        Debug.Log("[Avatar] Natural idle pose applied and baselines stored");
    }
    
    public Coroutine ExecuteCommand(string command, Dictionary<string, object> parameters)
    {
        if (isAnimating)
        {
            Debug.LogWarning($"[Avatar] Already animating, ignoring: {command}");
            return null;
        }

        isPaused = true;
        return StartCoroutine(ExecuteCommandWrapper(command, parameters));
    }

    private IEnumerator ExecuteCommandWrapper(string command, Dictionary<string, object> parameters)
    {
        yield return ExecuteCommandInternal(command, parameters);
        isPaused = false;
    }

    private IEnumerator ExecuteCommandInternal(string command, Dictionary<string, object> parameters)
    {
        parameters = parameters ?? new Dictionary<string, object>();
        
        switch (command)
        {
            case "gesture.wave":
                yield return ProceduralWave();
                break;
            case "gesture.point":
                string pointTarget = parameters.ContainsKey("target") ? parameters["target"].ToString() : null;
                yield return ProceduralPoint(pointTarget);
                break;
            case "gesture.reach":
                string reachTarget = parameters.ContainsKey("target") ? parameters["target"].ToString() : null;
                yield return ProceduralReach(reachTarget);
                break;
            case "gesture.nod":
                yield return ProceduralNod();
                break;
            case "gesture.shake_head":
                yield return ProceduralShakeHead();
                break;
            case "gesture.bow":
                yield return ProceduralBow();
                break;
            case "gesture.shrug":
                yield return ProceduralShrug();
                break;
            case "gesture.think":
                yield return ProceduralThink();
                break;
            case "locomotion.walk":
                string destination = parameters.ContainsKey("destination") ? parameters["destination"].ToString() : null;
                yield return ProceduralWalk(destination);
                break;
            case "look.at":
                string lookAtTarget = parameters.ContainsKey("target") ? parameters["target"].ToString() : null;
                yield return ProceduralLookAt(lookAtTarget);
                break;
            default:
                Debug.LogWarning($"[Avatar] Unknown command: {command}");
                break;
        }
    }
    
    private IEnumerator ProceduralWave()
    {
        isAnimating = true;
        Transform upperArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform lowerArm = GetBone(HumanBodyBones.RightLowerArm);
        Transform hand = GetBone(HumanBodyBones.RightHand);
        if (upperArm == null) { isAnimating = false; yield break; }
        Quaternion startUpper = upperArm.localRotation;
        Quaternion startLower = lowerArm != null ? lowerArm.localRotation : Quaternion.identity;
        Quaternion startHand = hand != null ? hand.localRotation : Quaternion.identity;
        Quaternion raiseArm = Quaternion.Euler(10, 0, -100);
        yield return RotateOverTime(upperArm, raiseArm, 0.3f, false, true);
        if (lowerArm != null)
        {
            Quaternion bendElbow = Quaternion.Euler(0, 0, -40);
            yield return RotateOverTime(lowerArm, bendElbow, 0.2f, false, true);
        }
        for (int i = 0; i < 3; i++)
        {
            if (hand != null)
            {
                yield return RotateOverTime(hand, startHand * Quaternion.Euler(0, 0, -40), 0.2f);
                yield return RotateOverTime(hand, startHand * Quaternion.Euler(0, 0, 25), 0.2f);
            }
            else yield return new WaitForSeconds(0.4f);
        }
        if (lowerArm != null)
            yield return RotateOverTime(lowerArm, startLower, 0.25f);
        yield return RotateOverTime(upperArm, startUpper, 0.35f);
        if (hand != null)
            hand.localRotation = startHand;
        isAnimating = false;
    }
    
    private IEnumerator ProceduralPoint(string targetName)
    {
        isAnimating = true;
        Transform shoulder = GetBone(HumanBodyBones.RightShoulder);
        Transform upperArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform lowerArm = GetBone(HumanBodyBones.RightLowerArm);
        Transform hand = GetBone(HumanBodyBones.RightHand);
        if (upperArm == null) { isAnimating = false; yield break; }
        Quaternion startUpper = upperArm.localRotation;
        Quaternion startLower = lowerArm != null ? lowerArm.localRotation : Quaternion.identity;
        Vector3 targetPos;
        GameObject targetObj = string.IsNullOrEmpty(targetName) ? null : GameObject.Find(targetName);
        if (targetObj != null)
            targetPos = targetObj.transform.position;
        else
            targetPos = transform.position + transform.forward * 2f;
        Vector3 shoulderPos = shoulder != null ? shoulder.position : upperArm.position;
        Vector3 toTarget = (targetPos - shoulderPos).normalized;
        Quaternion pointRotation = Quaternion.LookRotation(toTarget, Vector3.up);
        yield return RotateTowards(upperArm, pointRotation, 0.4f);
        if (lowerArm != null)
            yield return RotateOverTime(lowerArm, startLower * Quaternion.Euler(0, 0, -20), 0.3f);
        yield return new WaitForSeconds(1.5f);
        if (lowerArm != null)
            yield return RotateOverTime(lowerArm, startLower, 0.3f);
        yield return RotateTowards(upperArm, startUpper, 0.4f);
        isAnimating = false;
    }
    
    private IEnumerator ProceduralReach(string targetName)
    {
        isAnimating = true;
        Transform shoulder = GetBone(HumanBodyBones.RightShoulder);
        Transform upperArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform lowerArm = GetBone(HumanBodyBones.RightLowerArm);
        Transform hand = GetBone(HumanBodyBones.RightHand);
        if (upperArm == null) { isAnimating = false; yield break; }
        Quaternion startUpper = upperArm.localRotation;
        Quaternion startLower = lowerArm != null ? lowerArm.localRotation : Quaternion.identity;
        Vector3 targetPos;
        GameObject targetObj = string.IsNullOrEmpty(targetName) ? null : GameObject.Find(targetName);
        if (targetObj != null)
            targetPos = targetObj.transform.position;
        else
            targetPos = transform.position + transform.forward * 0.5f;
        if (lowerArm != null && hand != null)
            SolveTwoJointIK(upperArm, lowerArm, hand, targetPos);
        yield return new WaitForSeconds(1.0f);
        if (lowerArm != null)
            yield return RotateOverTime(lowerArm, startLower, 0.5f);
        yield return RotateTowards(upperArm, startUpper, 0.5f);
        isAnimating = false;
    }
    
    private IEnumerator ProceduralNod()
    {
        isAnimating = true;
        Transform head = GetBone(HumanBodyBones.Head);
        Transform neck = GetBone(HumanBodyBones.Neck);
        if (head == null) { isAnimating = false; yield break; }
        Quaternion startHead = head.localRotation;
        Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
        if (neck != null)
            yield return RotateOverTime(neck, startNeck * Quaternion.Euler(8, 0, 0), 0.2f);
        yield return RotateOverTime(head, startHead * Quaternion.Euler(20, 0, 0), 0.25f);
        yield return new WaitForSeconds(0.1f);
        yield return RotateOverTime(head, startHead, 0.25f);
        if (neck != null)
            yield return RotateOverTime(neck, startNeck, 0.2f);
        isAnimating = false;
    }
    
    private IEnumerator ProceduralShakeHead()
    {
        isAnimating = true;
        Transform head = GetBone(HumanBodyBones.Head);
        if (head == null) { isAnimating = false; yield break; }
        Quaternion startRot = head.localRotation;
        for (int i = 0; i < 2; i++)
        {
            yield return RotateOverTime(head, startRot * Quaternion.Euler(0, 25, 0), 0.2f);
            yield return RotateOverTime(head, startRot * Quaternion.Euler(0, -25, 0), 0.2f);
        }
        yield return RotateOverTime(head, startRot, 0.2f);
        isAnimating = false;
    }
    
    private IEnumerator ProceduralBow()
    {
        isAnimating = true;
        Transform spine = GetBone(HumanBodyBones.Spine);
        Transform head = GetBone(HumanBodyBones.Head);
        if (spine == null) { isAnimating = false; yield break; }
        Quaternion startSpine = spine.localRotation;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        yield return RotateOverTime(spine, startSpine * Quaternion.Euler(30, 0, 0), 0.4f);
        if (head != null)
            yield return RotateOverTime(head, startHead * Quaternion.Euler(15, 0, 0), 0.2f);
        yield return new WaitForSeconds(0.5f);
        if (head != null)
            yield return RotateOverTime(head, startHead, 0.2f);
        yield return RotateOverTime(spine, startSpine, 0.4f);
        isAnimating = false;
    }
    
    private IEnumerator ProceduralShrug()
    {
        isAnimating = true;
        Transform leftArm = GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform head = GetBone(HumanBodyBones.Head);
        if (leftArm == null || rightArm == null) { isAnimating = false; yield break; }
        Quaternion startLeft = leftArm.localRotation;
        Quaternion startRight = rightArm.localRotation;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        yield return RotateOverTime(leftArm, startLeft * Quaternion.Euler(-70, 0, 20), 0.3f);
        yield return RotateOverTime(rightArm, startRight * Quaternion.Euler(-70, 0, -20), 0.3f);
        if (head != null)
            yield return RotateOverTime(head, startHead * Quaternion.Euler(0, 0, 10), 0.2f);
        yield return new WaitForSeconds(0.4f);
        if (head != null)
            yield return RotateOverTime(head, startHead, 0.2f);
        yield return RotateOverTime(leftArm, startLeft, 0.3f);
        yield return RotateOverTime(rightArm, startRight, 0.3f);
        isAnimating = false;
    }
    
private IEnumerator ProceduralThink()
{
    isAnimating = true;
    Transform head = GetBone(HumanBodyBones.Head);
    Transform neck = GetBone(HumanBodyBones.Neck);
    Transform rightUpperArm = GetBone(HumanBodyBones.RightUpperArm);
    Transform rightLowerArm = GetBone(HumanBodyBones.RightLowerArm);
    Transform rightHand = GetBone(HumanBodyBones.RightHand);
    if (head == null) { isAnimating = false; yield break; }

    Quaternion startHead = head.localRotation;
    Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
    Quaternion startUpper = rightUpperArm != null ? rightUpperArm.localRotation : Quaternion.identity;
    Quaternion startLower = rightLowerArm != null ? rightLowerArm.localRotation : Quaternion.identity;
    Quaternion startHand = rightHand != null ? rightHand.localRotation : Quaternion.identity;

    if (rightUpperArm != null)
        yield return RotateOverTime(rightUpperArm, Quaternion.Euler(-50, 10, -30), 0.35f);
    if (rightLowerArm != null)
        yield return RotateOverTime(rightLowerArm, Quaternion.Euler(0, 0, -85), 0.25f);
    if (rightHand != null)
        yield return RotateOverTime(rightHand, Quaternion.Euler(20, -15, 0), 0.15f);

    yield return RotateOverTime(head, startHead * Quaternion.Euler(0, -12, 7), 0.2f);
    if (neck != null)
        yield return RotateOverTime(neck, startNeck * Quaternion.Euler(0, -6, 3), 0.2f);

    yield return new WaitForSeconds(1.2f);

    if (neck != null)
        yield return RotateOverTime(neck, startNeck, 0.2f);
    yield return RotateOverTime(head, startHead, 0.25f);
    if (rightHand != null)
        yield return RotateOverTime(rightHand, startHand, 0.15f);
    if (rightLowerArm != null)
        yield return RotateOverTime(rightLowerArm, startLower, 0.25f);
    if (rightUpperArm != null)
        yield return RotateOverTime(rightUpperArm, startUpper, 0.35f);

    isAnimating = false;
}
    
    private IEnumerator ProceduralWalk(string destination)
    {
        isAnimating = true;
        Vector3 targetPos;
        GameObject destObj = string.IsNullOrEmpty(destination) ? null : GameObject.Find(destination);
        if (destObj != null)
            targetPos = destObj.transform.position;
        else
            targetPos = transform.position + transform.forward * 2f;
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation((targetPos - startPos).normalized);
        float duration = Vector3.Distance(startPos, targetPos) / 1.5f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        transform.position = targetPos;
        isAnimating = false;
    }
    
    private IEnumerator ProceduralLookAt(string targetName)
    {
        isAnimating = true;
        Transform head = GetBone(HumanBodyBones.Head);
        if (head == null) { isAnimating = false; yield break; }
        GameObject targetObj = string.IsNullOrEmpty(targetName) ? null : GameObject.Find(targetName);
        if (targetObj != null)
        {
            Quaternion startRot = head.rotation;
            Vector3 direction = (targetObj.transform.position - head.position).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            yield return RotateTowards(head, lookRotation, 0.3f, true);
            yield return new WaitForSeconds(1.5f);
            yield return RotateTowards(head, startRot, 0.3f, true);
        }
        isAnimating = false;
    }
    
    private Transform GetBone(HumanBodyBones bone)
    {
        if (avatarAnimator != null && avatarAnimator.avatar != null && avatarAnimator.avatar.isHuman)
            return avatarAnimator.GetBoneTransform(bone);
        return null;
    }
    
    private void SolveTwoJointIK(Transform root, Transform mid, Transform tip, Vector3 target)
    {
        Vector3 rootToTarget = target - root.position;
        float targetDistance = rootToTarget.magnitude;
        float upperLength = (mid.position - root.position).magnitude;
        float lowerLength = (tip.position - mid.position).magnitude;
        targetDistance = Mathf.Min(targetDistance, upperLength + lowerLength - 0.01f);
        float acos = Mathf.Clamp((upperLength * upperLength + targetDistance * targetDistance - lowerLength * lowerLength) / (2 * upperLength * targetDistance), -1f, 1f);
        float angleA = Mathf.Acos(acos) * Mathf.Rad2Deg;
        root.rotation = Quaternion.LookRotation(rootToTarget) * Quaternion.Euler(-angleA, 0, 0);
        Vector3 midToTarget = target - mid.position;
        mid.rotation = Quaternion.LookRotation(midToTarget);
    }
    
private IEnumerator RotateOverTime(Transform target, Quaternion endRotation, float duration, bool worldSpace = false, bool absolute = false)
{
    Quaternion startRotation = worldSpace ? target.rotation : target.localRotation;
    float elapsed = 0f;
    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
        if (worldSpace)
            target.rotation = Quaternion.Slerp(startRotation, endRotation, t);
        else
            target.localRotation = Quaternion.Slerp(startRotation, endRotation, t);
        yield return null;
    }
    if (worldSpace)
        target.rotation = endRotation;
    else
        target.localRotation = endRotation;
}
    
    private IEnumerator RotateTowards(Transform target, Quaternion endRotation, float duration, bool worldSpace = false)
    {
        Quaternion startRotation = worldSpace ? target.rotation : target.localRotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            if (worldSpace)
                target.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            else
                target.localRotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }
        if (worldSpace)
            target.rotation = endRotation;
        else
            target.localRotation = endRotation;
    }

    public void SetAnimating(bool value)
    {
        isAnimating = value;
    }
}
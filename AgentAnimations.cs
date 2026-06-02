using System.Collections;
using UnityEngine;

public class AgentAnimations : MonoBehaviour
{
    private Animator avatarAnimator;
    private bool isAnimating = false;
    
    private Quaternion baseLeftUpperArm;
    private Quaternion baseRightUpperArm;
    private Quaternion baseLeftLowerArm;
    private Quaternion baseRightLowerArm;
    private Quaternion baseLeftHand;
    private Quaternion baseRightHand;
    private Quaternion baseSpine;
    private Quaternion baseChest;
    private Quaternion baseHead;
    private Quaternion baseNeck;

    private AgentAnimationsAdditions additions;

    public void Initialize(Animator animator)
    {
        avatarAnimator = animator;
        if (additions == null)
            additions = gameObject.AddComponent<AgentAnimationsAdditions>();
        additions.Initialize(this);
    }

    public bool IsAnimating => isAnimating;

    public Coroutine PlayAnimation(string animationName, float intensity)
    {
        if (avatarAnimator == null || avatarAnimator.avatar == null || !avatarAnimator.avatar.isHuman)
            return null;

        intensity = Mathf.Clamp01(intensity);

        switch (animationName)
        {
            case "wave": return StartCoroutine(AnimateWave(intensity));
            case "nod": return StartCoroutine(AnimateNod(intensity));
            case "shake_head":
            case "shakehead": return StartCoroutine(AnimateShakeHead(intensity));
            case "head_shake": return StartCoroutine(AnimateHeadShake(intensity));
            case "bow": return StartCoroutine(AnimateBow(intensity));
            case "shrug": return StartCoroutine(AnimateShrug(intensity));
            case "jump": return additions.PlayJump(intensity);
            case "dance": return additions.PlayDance(intensity);
            case "laugh": return additions.PlayLaugh(intensity);
            case "swing": return additions.PlaySwing(intensity);
            case "stretch": return additions.PlayStretch(intensity);
            case "yay": return additions.PlayYay(intensity);
            case "taunt": return additions.PlayTaunt(intensity);
            case "scare": return additions.PlayScare(intensity);
            case "refuse": return additions.PlayRefuse(intensity);
            case "snap": return additions.PlaySnap(intensity);
            case "being_cocky": return additions.PlayBeingCocky(intensity);
            case "angry_idle": return additions.PlayAngryIdle(intensity);
            default: return null;
        }
    }

    public void ApplyNaturalIdlePose()
    {
        Transform leftUpperArm = GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightUpperArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform leftLowerArm = GetBone(HumanBodyBones.LeftLowerArm);
        Transform rightLowerArm = GetBone(HumanBodyBones.RightLowerArm);
        Transform leftHand = GetBone(HumanBodyBones.LeftHand);
        Transform rightHand = GetBone(HumanBodyBones.RightHand);
        Transform spine = GetBone(HumanBodyBones.Spine);
        Transform chest = GetBone(HumanBodyBones.Chest);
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
        baseChest = chest != null ? chest.localRotation : Quaternion.identity;
        baseHead = head != null ? head.localRotation : Quaternion.identity;
        baseNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        Debug.Log("[Agent] Natural idle pose applied and baselines stored");
    }

    public Transform GetBone(HumanBodyBones bone)
    {
        if (avatarAnimator != null && avatarAnimator.avatar != null && avatarAnimator.avatar.isHuman)
            return avatarAnimator.GetBoneTransform(bone);
        return null;
    }

    public Quaternion ApplyRotation(Quaternion baseRot, Vector3 eulerOffset)
    {
        return Quaternion.Euler(baseRot.eulerAngles + eulerOffset);
    }

    public void SetAnimating(bool value)
    {
        isAnimating = value;
    }

    public Coroutine StartAnimationCoroutine(IEnumerator routine)
    {
        return StartCoroutine(routine);
    }

    private IEnumerator AnimateWave(float intensity)
    {
        isAnimating = true;
        Transform rightUpperArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform rightLowerArm = GetBone(HumanBodyBones.RightLowerArm);
        Transform rightHand = GetBone(HumanBodyBones.RightHand);
        
        if (rightUpperArm == null) { isAnimating = false; yield break; }

        Quaternion startUpper = rightUpperArm.localRotation;
        Quaternion startLower = rightLowerArm != null ? rightLowerArm.localRotation : Quaternion.identity;
        Quaternion startHand = rightHand != null ? rightHand.localRotation : Quaternion.identity;
        
        Quaternion raiseArm = startUpper * Quaternion.Euler(-90 * intensity, 0, -60 * intensity);
        yield return RotateOverTime(rightUpperArm, raiseArm, 0.3f);
        
        if (rightLowerArm != null)
        {
            Quaternion bendElbow = startLower * Quaternion.Euler(0, 0, -50 * intensity);
            yield return RotateOverTime(rightLowerArm, bendElbow, 0.2f);
        }

        for (int i = 0; i < 3; i++)
        {
            if (rightHand != null)
            {
                yield return RotateOverTime(rightHand, startHand * Quaternion.Euler(0, 0, -35 * intensity), 0.2f);
                yield return RotateOverTime(rightHand, startHand * Quaternion.Euler(0, 0, 20 * intensity), 0.2f);
            }
            else
            {
                yield return new WaitForSeconds(0.4f);
            }
        }

        if (rightLowerArm != null)
            yield return RotateOverTime(rightLowerArm, startLower, 0.25f);
        
        yield return RotateOverTime(rightUpperArm, startUpper, 0.35f);
        
        if (rightHand != null)
            rightHand.localRotation = startHand;

        isAnimating = false;
    }

    private IEnumerator AnimateNod(float intensity)
    {
        isAnimating = true;
        Transform head = GetBone(HumanBodyBones.Head);
        Transform neck = GetBone(HumanBodyBones.Neck);
        if (head == null) { isAnimating = false; yield break; }

        Quaternion startHead = head.localRotation;
        Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        float angle = 25 * intensity;
        
        for (int i = 0; i < 2; i++)
        {
            if (neck != null)
                yield return RotateOverTime(neck, ApplyRotation(startNeck, new Vector3(angle * 0.3f, 0, 0)), 0.15f);
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(angle, 0, 0)), 0.2f);
            
            if (neck != null)
                yield return RotateOverTime(neck, startNeck, 0.15f);
            yield return RotateOverTime(head, startHead, 0.2f);
        }
        
        isAnimating = false;
    }

    private IEnumerator AnimateShakeHead(float intensity)
    {
        isAnimating = true;
        Transform head = GetBone(HumanBodyBones.Head);
        Transform neck = GetBone(HumanBodyBones.Neck);
        if (head == null) { isAnimating = false; yield break; }

        Quaternion startHead = head.localRotation;
        Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        float angle = 30 * intensity;
        
        for (int i = 0; i < 3; i++)
        {
            if (neck != null)
                yield return RotateOverTime(neck, ApplyRotation(startNeck, new Vector3(0, angle * 0.3f, 0)), 0.15f);
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(0, angle, 0)), 0.18f);
            
            if (neck != null)
                yield return RotateOverTime(neck, ApplyRotation(startNeck, new Vector3(0, -angle * 0.3f, 0)), 0.15f);
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(0, -angle, 0)), 0.18f);
        }
        
        if (neck != null)
            yield return RotateOverTime(neck, startNeck, 0.15f);
        yield return RotateOverTime(head, startHead, 0.2f);
        
        isAnimating = false;
    }

    private IEnumerator AnimateHeadShake(float intensity)
    {
        isAnimating = true;
        Transform head = GetBone(HumanBodyBones.Head);
        Transform neck = GetBone(HumanBodyBones.Neck);
        if (head == null) { isAnimating = false; yield break; }

        Quaternion startHead = head.localRotation;
        Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        float angle = 30 * intensity;
        
        for (int i = 0; i < 3; i++)
        {
            if (neck != null)
                yield return RotateOverTime(neck, ApplyRotation(startNeck, new Vector3(0, angle * 0.3f, 0)), 0.15f);
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(0, angle, 0)), 0.18f);
            
            if (neck != null)
                yield return RotateOverTime(neck, ApplyRotation(startNeck, new Vector3(0, -angle * 0.3f, 0)), 0.15f);
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(0, -angle, 0)), 0.18f);
        }
        
        if (neck != null)
            yield return RotateOverTime(neck, startNeck, 0.15f);
        yield return RotateOverTime(head, startHead, 0.2f);
        
        isAnimating = false;
    }

    private IEnumerator AnimateBow(float intensity)
    {
        isAnimating = true;
        Transform spine = GetBone(HumanBodyBones.Spine);
        Transform head = GetBone(HumanBodyBones.Head);
        if (spine == null) { isAnimating = false; yield break; }

        Quaternion startSpine = spine.localRotation;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        
        yield return RotateOverTime(spine, ApplyRotation(startSpine, new Vector3(40 * intensity, 0, 0)), 0.4f);
        if (head != null)
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(20 * intensity, 0, 0)), 0.2f);
        
        yield return new WaitForSeconds(0.6f);
        
        if (head != null)
            yield return RotateOverTime(head, startHead, 0.2f);
        yield return RotateOverTime(spine, startSpine, 0.4f);
        
        isAnimating = false;
    }

    private IEnumerator AnimateShrug(float intensity)
    {
        isAnimating = true;
        Transform leftArm = GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = GetBone(HumanBodyBones.RightUpperArm);
        Transform head = GetBone(HumanBodyBones.Head);
        if (leftArm == null || rightArm == null) { isAnimating = false; yield break; }

        Quaternion startLeft = leftArm.localRotation;
        Quaternion startRight = rightArm.localRotation;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        
        yield return RotateOverTime(leftArm, ApplyRotation(startLeft, new Vector3(-70 * intensity, 0, 25 * intensity)), 0.3f);
        yield return RotateOverTime(rightArm, ApplyRotation(startRight, new Vector3(-70 * intensity, 0, -25 * intensity)), 0.3f);
        if (head != null)
            yield return RotateOverTime(head, ApplyRotation(startHead, new Vector3(0, 0, 12 * intensity)), 0.2f);
        
        yield return new WaitForSeconds(0.5f);
        
        if (head != null)
            yield return RotateOverTime(head, startHead, 0.2f);
        yield return RotateOverTime(leftArm, startLeft, 0.3f);
        yield return RotateOverTime(rightArm, startRight, 0.3f);
        
        isAnimating = false;
    }

    public IEnumerator RotateOverTime(Transform target, Quaternion endRotation, float duration, bool world = false)
    {
        Quaternion startRotation = world ? target.rotation : target.localRotation;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            
            if (world)
                target.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            else
                target.localRotation = Quaternion.Slerp(startRotation, endRotation, t);
            
            yield return null;
        }
        
        if (world)
            target.rotation = endRotation;
        else
            target.localRotation = endRotation;
    }

    public IEnumerator MoveOverTime(Transform target, Vector3 endPosition, float duration)
    {
        Vector3 startPosition = target.position;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            
            target.position = Vector3.Lerp(startPosition, endPosition, t);
            yield return null;
        }
        
        target.position = endPosition;
    }
}
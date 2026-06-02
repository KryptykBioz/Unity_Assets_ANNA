using System.Collections;
using UnityEngine;

public class AgentAnimationsAdditions : MonoBehaviour
{
    private AgentAnimations mainAnimations;

    public void Initialize(AgentAnimations main)
    {
        mainAnimations = main;
    }

    public Coroutine PlayJump(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateJump(intensity));
    }

    public Coroutine PlayDance(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateDance(intensity));
    }

    public Coroutine PlayLaugh(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateLaugh(intensity));
    }

    public Coroutine PlaySwing(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateSwing(intensity));
    }

    public Coroutine PlayStretch(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateStretch(intensity));
    }

    public Coroutine PlayYay(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateYay(intensity));
    }

    public Coroutine PlayTaunt(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateTaunt(intensity));
    }

    public Coroutine PlayScare(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateScare(intensity));
    }

    public Coroutine PlayRefuse(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateRefuse(intensity));
    }

    public Coroutine PlaySnap(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateSnap(intensity));
    }

    public Coroutine PlayBeingCocky(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateBeingCocky(intensity));
    }

    public Coroutine PlayAngryIdle(float intensity)
    {
        return mainAnimations.StartAnimationCoroutine(AnimateAngryIdle(intensity));
    }

    private IEnumerator AnimateJump(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform hips = mainAnimations.GetBone(HumanBodyBones.Hips);
        if (hips == null) { mainAnimations.SetAnimating(false); yield break; }

        Vector3 startPos = hips.position;
        float jumpHeight = 0.5f * intensity;
        
        yield return mainAnimations.MoveOverTime(hips, startPos + Vector3.up * jumpHeight, 0.3f);
        yield return new WaitForSeconds(0.1f);
        yield return mainAnimations.MoveOverTime(hips, startPos, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateDance(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform hips = mainAnimations.GetBone(HumanBodyBones.Hips);
        Transform leftArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        if (hips == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startHips = hips.localRotation;
        Quaternion startLeft = leftArm != null ? leftArm.localRotation : Quaternion.identity;
        Quaternion startRight = rightArm != null ? rightArm.localRotation : Quaternion.identity;
        
        for (int i = 0; i < 4; i++)
        {
            yield return mainAnimations.RotateOverTime(hips, mainAnimations.ApplyRotation(startHips, new Vector3(0, 15 * intensity, 0)), 0.2f);
            if (leftArm != null)
                yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-80 * intensity, 0, 40 * intensity)), 0.2f);
            if (rightArm != null)
                yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-80 * intensity, 0, -40 * intensity)), 0.2f);
            
            yield return mainAnimations.RotateOverTime(hips, mainAnimations.ApplyRotation(startHips, new Vector3(0, -15 * intensity, 0)), 0.2f);
            if (leftArm != null)
                yield return mainAnimations.RotateOverTime(leftArm, startLeft, 0.2f);
            if (rightArm != null)
                yield return mainAnimations.RotateOverTime(rightArm, startRight, 0.2f);
        }
        
        yield return mainAnimations.RotateOverTime(hips, startHips, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateLaugh(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform spine = mainAnimations.GetBone(HumanBodyBones.Spine);
        Transform chest = mainAnimations.GetBone(HumanBodyBones.Chest);
        Transform head = mainAnimations.GetBone(HumanBodyBones.Head);
        if (spine == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startSpine = spine.localRotation;
        Quaternion startChest = chest != null ? chest.localRotation : Quaternion.identity;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        
        for (int i = 0; i < 3; i++)
        {
            yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(-10 * intensity, 0, 0)), 0.15f);
            if (chest != null)
                yield return mainAnimations.RotateOverTime(chest, mainAnimations.ApplyRotation(startChest, new Vector3(-5 * intensity, 0, 0)), 0.1f);
            if (head != null)
                yield return mainAnimations.RotateOverTime(head, mainAnimations.ApplyRotation(startHead, new Vector3(8 * intensity, 0, 0)), 0.1f);
            
            yield return new WaitForSeconds(0.1f);
            
            yield return mainAnimations.RotateOverTime(spine, startSpine, 0.15f);
            if (chest != null)
                yield return mainAnimations.RotateOverTime(chest, startChest, 0.1f);
            if (head != null)
                yield return mainAnimations.RotateOverTime(head, startHead, 0.1f);
        }
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateSwing(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform hips = mainAnimations.GetBone(HumanBodyBones.Hips);
        Transform spine = mainAnimations.GetBone(HumanBodyBones.Spine);
        if (hips == null || spine == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startHips = hips.localRotation;
        Quaternion startSpine = spine.localRotation;
        
        for (int i = 0; i < 3; i++)
        {
            yield return mainAnimations.RotateOverTime(hips, mainAnimations.ApplyRotation(startHips, new Vector3(0, 0, 20 * intensity)), 0.3f);
            yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(0, 0, -15 * intensity)), 0.2f);
            
            yield return mainAnimations.RotateOverTime(hips, mainAnimations.ApplyRotation(startHips, new Vector3(0, 0, -20 * intensity)), 0.3f);
            yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(0, 0, 15 * intensity)), 0.2f);
        }
        
        yield return mainAnimations.RotateOverTime(hips, startHips, 0.3f);
        yield return mainAnimations.RotateOverTime(spine, startSpine, 0.2f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateStretch(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform leftArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform spine = mainAnimations.GetBone(HumanBodyBones.Spine);
        if (leftArm == null || rightArm == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startLeft = leftArm.localRotation;
        Quaternion startRight = rightArm.localRotation;
        Quaternion startSpine = spine != null ? spine.localRotation : Quaternion.identity;
        
        if (spine != null)
            yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(-15 * intensity, 0, 0)), 0.4f);
        
        yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-100 * intensity, 0, 30 * intensity)), 0.5f);
        yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-100 * intensity, 0, -30 * intensity)), 0.5f);
        
        yield return new WaitForSeconds(1.0f);
        
        yield return mainAnimations.RotateOverTime(leftArm, startLeft, 0.5f);
        yield return mainAnimations.RotateOverTime(rightArm, startRight, 0.5f);
        
        if (spine != null)
            yield return mainAnimations.RotateOverTime(spine, startSpine, 0.4f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateYay(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform leftArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform leftLowerArm = mainAnimations.GetBone(HumanBodyBones.LeftLowerArm);
        Transform rightLowerArm = mainAnimations.GetBone(HumanBodyBones.RightLowerArm);
        if (leftArm == null || rightArm == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startLeft = leftArm.localRotation;
        Quaternion startRight = rightArm.localRotation;
        Quaternion startLeftLower = leftLowerArm != null ? leftLowerArm.localRotation : Quaternion.identity;
        Quaternion startRightLower = rightLowerArm != null ? rightLowerArm.localRotation : Quaternion.identity;
        
        yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-120 * intensity, 0, 40 * intensity)), 0.3f);
        yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-120 * intensity, 0, -40 * intensity)), 0.3f);
        
        if (leftLowerArm != null)
            yield return mainAnimations.RotateOverTime(leftLowerArm, mainAnimations.ApplyRotation(startLeftLower, new Vector3(0, 0, -30 * intensity)), 0.2f);
        if (rightLowerArm != null)
            yield return mainAnimations.RotateOverTime(rightLowerArm, mainAnimations.ApplyRotation(startRightLower, new Vector3(0, 0, 30 * intensity)), 0.2f);
        
        for (int i = 0; i < 2; i++)
        {
            yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-130 * intensity, 0, 50 * intensity)), 0.15f);
            yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-130 * intensity, 0, -50 * intensity)), 0.15f);
            
            yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-110 * intensity, 0, 30 * intensity)), 0.15f);
            yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-110 * intensity, 0, -30 * intensity)), 0.15f);
        }
        
        if (leftLowerArm != null)
            yield return mainAnimations.RotateOverTime(leftLowerArm, startLeftLower, 0.2f);
        if (rightLowerArm != null)
            yield return mainAnimations.RotateOverTime(rightLowerArm, startRightLower, 0.2f);
        
        yield return mainAnimations.RotateOverTime(leftArm, startLeft, 0.3f);
        yield return mainAnimations.RotateOverTime(rightArm, startRight, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateTaunt(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform leftHand = mainAnimations.GetBone(HumanBodyBones.LeftHand);
        Transform rightHand = mainAnimations.GetBone(HumanBodyBones.RightHand);
        Transform head = mainAnimations.GetBone(HumanBodyBones.Head);
        if (leftHand == null && rightHand == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startLeft = leftHand != null ? leftHand.localRotation : Quaternion.identity;
        Quaternion startRight = rightHand != null ? rightHand.localRotation : Quaternion.identity;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        
        if (head != null)
            yield return mainAnimations.RotateOverTime(head, mainAnimations.ApplyRotation(startHead, new Vector3(0, 12 * intensity, 8 * intensity)), 0.3f);
        
        for (int i = 0; i < 3; i++)
        {
            if (leftHand != null)
                yield return mainAnimations.RotateOverTime(leftHand, mainAnimations.ApplyRotation(startLeft, new Vector3(0, 0, 30 * intensity)), 0.15f);
            if (rightHand != null)
                yield return mainAnimations.RotateOverTime(rightHand, mainAnimations.ApplyRotation(startRight, new Vector3(0, 0, -30 * intensity)), 0.15f);
            
            if (leftHand != null)
                yield return mainAnimations.RotateOverTime(leftHand, startLeft, 0.15f);
            if (rightHand != null)
                yield return mainAnimations.RotateOverTime(rightHand, startRight, 0.15f);
        }
        
        if (head != null)
            yield return mainAnimations.RotateOverTime(head, startHead, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateScare(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform leftArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform head = mainAnimations.GetBone(HumanBodyBones.Head);
        Transform spine = mainAnimations.GetBone(HumanBodyBones.Spine);
        if (spine == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startLeft = leftArm != null ? leftArm.localRotation : Quaternion.identity;
        Quaternion startRight = rightArm != null ? rightArm.localRotation : Quaternion.identity;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        Quaternion startSpine = spine.localRotation;
        
        yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(10 * intensity, 0, 0)), 0.15f);
        
        if (leftArm != null)
            yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-90 * intensity, 0, 60 * intensity)), 0.2f);
        if (rightArm != null)
            yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-90 * intensity, 0, -60 * intensity)), 0.2f);
        
        if (head != null)
            yield return mainAnimations.RotateOverTime(head, mainAnimations.ApplyRotation(startHead, new Vector3(-8 * intensity, 0, 0)), 0.15f);
        
        yield return new WaitForSeconds(0.8f);
        
        if (head != null)
            yield return mainAnimations.RotateOverTime(head, startHead, 0.2f);
        
        if (leftArm != null)
            yield return mainAnimations.RotateOverTime(leftArm, startLeft, 0.3f);
        if (rightArm != null)
            yield return mainAnimations.RotateOverTime(rightArm, startRight, 0.3f);
        
        yield return mainAnimations.RotateOverTime(spine, startSpine, 0.2f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateRefuse(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform leftArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform leftHand = mainAnimations.GetBone(HumanBodyBones.LeftHand);
        Transform rightHand = mainAnimations.GetBone(HumanBodyBones.RightHand);
        Transform head = mainAnimations.GetBone(HumanBodyBones.Head);
        if (leftArm == null || rightArm == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startLeft = leftArm.localRotation;
        Quaternion startRight = rightArm.localRotation;
        Quaternion startLeftHand = leftHand != null ? leftHand.localRotation : Quaternion.identity;
        Quaternion startRightHand = rightHand != null ? rightHand.localRotation : Quaternion.identity;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        
        yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-90 * intensity, 0, 50 * intensity)), 0.3f);
        yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-90 * intensity, 0, -50 * intensity)), 0.3f);
        
        if (leftHand != null)
            leftHand.localRotation = mainAnimations.ApplyRotation(startLeftHand, new Vector3(0, 0, -40 * intensity));
        if (rightHand != null)
            rightHand.localRotation = mainAnimations.ApplyRotation(startRightHand, new Vector3(0, 0, 40 * intensity));
        
        if (head != null)
            yield return mainAnimations.RotateOverTime(head, mainAnimations.ApplyRotation(startHead, new Vector3(0, 20 * intensity, -10 * intensity)), 0.2f);
        
        for (int i = 0; i < 2; i++)
        {
            yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-100 * intensity, 0, 60 * intensity)), 0.15f);
            yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-100 * intensity, 0, -60 * intensity)), 0.15f);
            
            yield return mainAnimations.RotateOverTime(leftArm, mainAnimations.ApplyRotation(startLeft, new Vector3(-80 * intensity, 0, 40 * intensity)), 0.15f);
            yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(-80 * intensity, 0, -40 * intensity)), 0.15f);
        }
        
        if (head != null)
            yield return mainAnimations.RotateOverTime(head, startHead, 0.2f);
        
        if (leftHand != null)
            leftHand.localRotation = startLeftHand;
        if (rightHand != null)
            rightHand.localRotation = startRightHand;
        
        yield return mainAnimations.RotateOverTime(leftArm, startLeft, 0.3f);
        yield return mainAnimations.RotateOverTime(rightArm, startRight, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateSnap(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform rightLowerArm = mainAnimations.GetBone(HumanBodyBones.RightLowerArm);
        Transform rightHand = mainAnimations.GetBone(HumanBodyBones.RightHand);
        if (rightArm == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startArm = rightArm.localRotation;
        Quaternion startLower = rightLowerArm != null ? rightLowerArm.localRotation : Quaternion.identity;
        Quaternion startHand = rightHand != null ? rightHand.localRotation : Quaternion.identity;
        
        yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startArm, new Vector3(-80 * intensity, 0, -60 * intensity)), 0.25f);
        
        if (rightLowerArm != null)
            yield return mainAnimations.RotateOverTime(rightLowerArm, mainAnimations.ApplyRotation(startLower, new Vector3(0, 0, -70 * intensity)), 0.2f);
        
        if (rightHand != null)
        {
            yield return mainAnimations.RotateOverTime(rightHand, mainAnimations.ApplyRotation(startHand, new Vector3(25 * intensity, 0, 0)), 0.1f);
            yield return new WaitForSeconds(0.05f);
            yield return mainAnimations.RotateOverTime(rightHand, startHand, 0.1f);
        }
        
        yield return new WaitForSeconds(0.3f);
        
        if (rightLowerArm != null)
            yield return mainAnimations.RotateOverTime(rightLowerArm, startLower, 0.2f);
        
        yield return mainAnimations.RotateOverTime(rightArm, startArm, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateBeingCocky(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform head = mainAnimations.GetBone(HumanBodyBones.Head);
        Transform neck = mainAnimations.GetBone(HumanBodyBones.Neck);
        Transform spine = mainAnimations.GetBone(HumanBodyBones.Spine);
        Transform chest = mainAnimations.GetBone(HumanBodyBones.Chest);
        Transform rightArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform leftArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        
        if (head == null) { mainAnimations.SetAnimating(false); yield break; }

        Quaternion startHead = head.localRotation;
        Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
        Quaternion startSpine = spine != null ? spine.localRotation : Quaternion.identity;
        Quaternion startChest = chest != null ? chest.localRotation : Quaternion.identity;
        Quaternion startRight = rightArm != null ? rightArm.localRotation : Quaternion.identity;
        Quaternion startLeft = leftArm != null ? leftArm.localRotation : Quaternion.identity;
        
        if (spine != null)
            yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(-8 * intensity, 0, 0)), 0.3f);
        if (chest != null)
            yield return mainAnimations.RotateOverTime(chest, mainAnimations.ApplyRotation(startChest, new Vector3(-5 * intensity, 0, 3 * intensity)), 0.25f);
        
        if (neck != null)
            yield return mainAnimations.RotateOverTime(neck, mainAnimations.ApplyRotation(startNeck, new Vector3(5 * intensity, -8 * intensity, 0)), 0.25f);
        yield return mainAnimations.RotateOverTime(head, mainAnimations.ApplyRotation(startHead, new Vector3(10 * intensity, -12 * intensity, -8 * intensity)), 0.3f);
        
        if (rightArm != null)
            yield return mainAnimations.RotateOverTime(rightArm, mainAnimations.ApplyRotation(startRight, new Vector3(0, 0, -85 * intensity)), 0.25f);
        if (leftArm != null)
            leftArm.localRotation = mainAnimations.ApplyRotation(startLeft, new Vector3(0, 0, 80 * intensity));
        
        yield return new WaitForSeconds(1.2f);
        
        if (leftArm != null)
            yield return mainAnimations.RotateOverTime(leftArm, startLeft, 0.3f);
        if (rightArm != null)
            yield return mainAnimations.RotateOverTime(rightArm, startRight, 0.3f);
        
        yield return mainAnimations.RotateOverTime(head, startHead, 0.3f);
        if (neck != null)
            yield return mainAnimations.RotateOverTime(neck, startNeck, 0.25f);
        
        if (chest != null)
            yield return mainAnimations.RotateOverTime(chest, startChest, 0.25f);
        if (spine != null)
            yield return mainAnimations.RotateOverTime(spine, startSpine, 0.3f);
        
        mainAnimations.SetAnimating(false);
    }

    private IEnumerator AnimateAngryIdle(float intensity)
    {
        mainAnimations.SetAnimating(true);
        Transform leftUpperArm = mainAnimations.GetBone(HumanBodyBones.LeftUpperArm);
        Transform rightUpperArm = mainAnimations.GetBone(HumanBodyBones.RightUpperArm);
        Transform leftLowerArm = mainAnimations.GetBone(HumanBodyBones.LeftLowerArm);
        Transform rightLowerArm = mainAnimations.GetBone(HumanBodyBones.RightLowerArm);
        Transform leftHand = mainAnimations.GetBone(HumanBodyBones.LeftHand);
        Transform rightHand = mainAnimations.GetBone(HumanBodyBones.RightHand);
        Transform spine = mainAnimations.GetBone(HumanBodyBones.Spine);
        Transform chest = mainAnimations.GetBone(HumanBodyBones.Chest);
        Transform head = mainAnimations.GetBone(HumanBodyBones.Head);
        Transform neck = mainAnimations.GetBone(HumanBodyBones.Neck);
        
        Quaternion startLeftUpper = leftUpperArm != null ? leftUpperArm.localRotation : Quaternion.identity;
        Quaternion startRightUpper = rightUpperArm != null ? rightUpperArm.localRotation : Quaternion.identity;
        Quaternion startLeftLower = leftLowerArm != null ? leftLowerArm.localRotation : Quaternion.identity;
        Quaternion startRightLower = rightLowerArm != null ? rightLowerArm.localRotation : Quaternion.identity;
        Quaternion startLeftHand = leftHand != null ? leftHand.localRotation : Quaternion.identity;
        Quaternion startRightHand = rightHand != null ? rightHand.localRotation : Quaternion.identity;
        Quaternion startSpine = spine != null ? spine.localRotation : Quaternion.identity;
        Quaternion startChest = chest != null ? chest.localRotation : Quaternion.identity;
        Quaternion startHead = head != null ? head.localRotation : Quaternion.identity;
        Quaternion startNeck = neck != null ? neck.localRotation : Quaternion.identity;
        
        float duration = 0.5f;
        
        if (leftUpperArm != null)
            yield return mainAnimations.RotateOverTime(leftUpperArm, mainAnimations.ApplyRotation(startLeftUpper, new Vector3(0, 0, -5)), duration);
        if (rightUpperArm != null)
            yield return mainAnimations.RotateOverTime(rightUpperArm, mainAnimations.ApplyRotation(startRightUpper, new Vector3(0, 0, 5)), duration);
        
        if (leftLowerArm != null)
            yield return mainAnimations.RotateOverTime(leftLowerArm, mainAnimations.ApplyRotation(startLeftLower, new Vector3(0, 0, -85 * intensity)), duration);
        if (rightLowerArm != null)
            yield return mainAnimations.RotateOverTime(rightLowerArm, mainAnimations.ApplyRotation(startRightLower, new Vector3(0, 0, 85 * intensity)), duration);
        
        if (leftHand != null)
            leftHand.localRotation = mainAnimations.ApplyRotation(startLeftHand, new Vector3(-25 * intensity, 10 * intensity, 15 * intensity));
        if (rightHand != null)
            rightHand.localRotation = mainAnimations.ApplyRotation(startRightHand, new Vector3(-25 * intensity, -10 * intensity, -15 * intensity));
        
        if (spine != null)
            yield return mainAnimations.RotateOverTime(spine, mainAnimations.ApplyRotation(startSpine, new Vector3(-1, 0, 0)), duration);
        
        if (chest != null)
            yield return mainAnimations.RotateOverTime(chest, mainAnimations.ApplyRotation(startChest, new Vector3(5 * intensity, 0, 0)), duration);
        
        if (neck != null)
            yield return mainAnimations.RotateOverTime(neck, mainAnimations.ApplyRotation(startNeck, new Vector3(3 * intensity, 0, 0)), duration);
        
        if (head != null)
            head.localRotation = mainAnimations.ApplyRotation(startHead, new Vector3(-2 * intensity, 0, 0));
        
        mainAnimations.SetAnimating(false);
    }
}
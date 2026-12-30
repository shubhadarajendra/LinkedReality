using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

public class PalmPanel : MonoBehaviour
{
    public RectTransform card;         // the visible background of this panel
    public float width = 0.2f;         // real width in metres
    public float height = 0.12f;       // metres above the palm
    public Transform waitFor;          // stay hidden until this panel is closed

    readonly List<XRHandSubsystem> hands = new List<XRHandSubsystem>();

    void Start()
    {
        foreach (var c in GetComponentsInChildren<Canvas>(true))
            if (c.isRootCanvas) c.renderMode = RenderMode.WorldSpace;

        Canvas.ForceUpdateCanvases();
        float current = card.rect.width * Mathf.Abs(card.lossyScale.x);
        if (current > 0) transform.localScale *= width / current;
    }

    void LateUpdate()
    {
        var canvas = GetComponent<Canvas>();
        if (canvas && waitFor) canvas.enabled = waitFor.localScale == Vector3.zero;

        var head = Camera.main.transform;
        if (RightHandIsNear(head.parent)) return;   // hold still while you press

        Vector3 target;
        if (TryGetLeftHand(out var local))
            target = head.parent.TransformPoint(local) + Vector3.up * height;
        else   // no hand found: keep the panel in front of the player
            target = head.position + head.forward * 0.6f - Vector3.up * 0.15f;

        // Face the player, then centre the visible card on the target
        var facing = Quaternion.LookRotation(target - head.position);
        transform.rotation = facing * Quaternion.Inverse(card.rotation) * transform.rotation;
        transform.position += target - card.TransformPoint(card.rect.center);
    }

    bool RightHandIsNear(Transform origin)
    {
        Vector3 local = default;
        bool found = false;

        SubsystemManager.GetSubsystems(hands);
        foreach (var h in hands)
        {
            if (h.running && h.rightHand.isTracked &&
                h.rightHand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out var pose))
            {
                local = pose.position;
                found = true;
            }
        }

        if (!found)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            found = device.isValid &&
                    device.TryGetFeatureValue(CommonUsages.devicePosition, out local);
        }

        return found && Vector3.Distance(origin.TransformPoint(local),
                                         card.TransformPoint(card.rect.center)) < 0.18f;
    }

    // Works with bare hands or a left controller
    bool TryGetLeftHand(out Vector3 position)
    {
        SubsystemManager.GetSubsystems(hands);
        foreach (var h in hands)
        {
            if (h.running && h.leftHand.isTracked &&
                h.leftHand.GetJoint(XRHandJointID.Palm).TryGetPose(out var pose))
            {
                position = pose.position;
                return true;
            }
        }

        position = default;
        var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        return device.isValid &&
               device.TryGetFeatureValue(CommonUsages.devicePosition, out position);
    }
}
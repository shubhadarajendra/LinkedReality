using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Hands;

public class PalmPanel : MonoBehaviour
{
    public float height = 0.12f;       // metres above the palm
    public Transform waitFor;          // stay hidden until this panel is closed

    readonly List<XRHandSubsystem> hands = new List<XRHandSubsystem>();

    void LateUpdate()
    {
        var canvas = GetComponent<Canvas>();
        if (canvas && waitFor) canvas.enabled = waitFor.localScale.x < 0.01f;

        SubsystemManager.GetSubsystems(hands);
        if (hands.Count == 0 || !hands[0].leftHand.isTracked) return;

        var palm = hands[0].leftHand.GetJoint(XRHandJointID.Palm);
        if (!palm.TryGetPose(out var pose)) return;

        var head = Camera.main.transform;
        var position = head.parent.TransformPoint(pose.position) + Vector3.up * height;
        transform.position = position;
        transform.rotation = Quaternion.LookRotation(position - head.position);
    }
}
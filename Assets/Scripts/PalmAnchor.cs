
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Hands;

public class PalmAnchor : MonoBehaviour
{
    [SerializeField] private bool useRightHand = true;
    [SerializeField] private GameObject thumbMount;

    private XRHandSubsystem handSubsystem;

    private readonly List<XRHandSubsystem> subsystems
        = new List<XRHandSubsystem>();

    void LateUpdate()
    {
        if (handSubsystem == null || !handSubsystem.running)
        {
            subsystems.Clear();
            SubsystemManager.GetSubsystems(subsystems);

            handSubsystem = subsystems.Find(s => s.running);
        }

        if (handSubsystem == null || !handSubsystem.running)
        {
            SetThumbVisible(false);
            return;
        }

        XRHand hand = useRightHand
            ? handSubsystem.rightHand
            : handSubsystem.leftHand;

        if (hand.isTracked &&
            hand.GetJoint(XRHandJointID.Palm)
                .TryGetPose(out Pose palm) &&
            hand.GetJoint(XRHandJointID.Wrist)
                .TryGetPose(out Pose wrist) &&
            hand.GetJoint(XRHandJointID.ThumbMetacarpal)
                .TryGetPose(out Pose thumb) &&
            hand.GetJoint(XRHandJointID.MiddleProximal)
                .TryGetPose(out Pose middle) &&
            hand.GetJoint(XRHandJointID.IndexProximal)
                .TryGetPose(out Pose index) &&
            hand.GetJoint(XRHandJointID.LittleProximal)
                .TryGetPose(out Pose little))
        {
            Vector3 forward =
                (middle.position - wrist.position).normalized;

            Vector3 across = little.position - index.position;

            Vector3 sideways =
                Vector3.ProjectOnPlane(across, forward).normalized;

            // Mirror the biological thumb across the hand.
            Vector3 attachment = thumb.position -
                2f * Vector3.Dot(
                    thumb.position - wrist.position, sideways
                ) * sideways;

            // Optional fine-tuning proportional to hand size.
            attachment += sideways * across.magnitude * 0.1f;

            transform.localPosition = attachment;
            transform.localRotation = palm.rotation;

            SetThumbVisible(true);
        }
        else
        {
            SetThumbVisible(false);
        }
    }

    private void SetThumbVisible(bool visible)
    {
        if (thumbMount != null &&
            thumbMount.activeSelf != visible)
        {
            thumbMount.SetActive(visible);
        }
    }
}

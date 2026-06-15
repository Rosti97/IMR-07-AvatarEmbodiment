using UnityEngine;
using UnityEngine.XR.Hands;
using System.Collections.Generic;

// made with love and the help of claude <3

public class MixamoHandDriverV2 : MonoBehaviour
{
    public Handedness handedness = Handedness.Left;

    [System.Serializable]
    public class JointBoneMap
    {
        public XRHandJointID jointId;
        public Transform bone;
        public Vector3 rotationOffset;
    }

    public List<JointBoneMap> mappings = new();
    public Vector3 globalRotationOffset;

    private XRHandSubsystem _subsystem;
    private readonly Dictionary<int, Quaternion> _pendingRotations = new();
    private bool _hasNewData = false;

    void OnEnable()
    {
        var subsystems = new List<XRHandSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);
        if (subsystems.Count > 0)
        {
            _subsystem = subsystems[0];
            _subsystem.updatedHands += OnUpdatedHands;
        }
    }

    void OnDisable()
    {
        if (_subsystem != null)
            _subsystem.updatedHands -= OnUpdatedHands;
    }

    void OnUpdatedHands(XRHandSubsystem subsystem,
        XRHandSubsystem.UpdateSuccessFlags flags,
        XRHandSubsystem.UpdateType updateType)
    {
        if (updateType != XRHandSubsystem.UpdateType.Dynamic) return;

        XRHand hand = handedness == Handedness.Left
            ? subsystem.leftHand
            : subsystem.rightHand;

        if (!hand.isTracked) return;

        lock (_pendingRotations)
        {
            _pendingRotations.Clear();
            for (int i = 0; i < mappings.Count; i++)
            {
                var joint = hand.GetJoint(mappings[i].jointId);
                if (joint.TryGetPose(out Pose pose))
                    _pendingRotations[i] = pose.rotation;
            }
            _hasNewData = true;
        }
    }

    void LateUpdate()
    {
        if (!_hasNewData) return;

        lock (_pendingRotations)
        {
            foreach (var kvp in _pendingRotations)
            {
                var map = mappings[kvp.Key];
                if (map.bone == null) continue;

                Quaternion worldRot =
                    Quaternion.Euler(globalRotationOffset) *
                    kvp.Value *
                    Quaternion.Euler(map.rotationOffset);

                // Convert world rotation to local space relative to parent
                if (map.bone.parent != null)
                    map.bone.localRotation = Quaternion.Inverse(map.bone.parent.rotation) * worldRot;
                else
                    map.bone.rotation = worldRot;
            }
            _hasNewData = false;
        }
    }
}
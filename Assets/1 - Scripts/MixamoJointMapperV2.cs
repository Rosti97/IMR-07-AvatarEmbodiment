#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.XR.Hands;
using System.Collections.Generic;

// made with love and the help of claude <3

public class MixamoHandJointMapperV2 : EditorWindow
{
    [MenuItem("Tools/Mixamo Hand Joint Mapper V2")]
    static void Open() => GetWindow<MixamoHandJointMapperV2>("Hand Joint Mapper");

    enum Side { Left, Right }

    Side side = Side.Left;

    MixamoHandDriverV2 driver;
    Transform mixamoRoot;

    static readonly Dictionary<string, XRHandJointID> MixamoToJoint = new()
    {
        // name of mixamo hand bones are mapped to the XR Hand joints
        { "LeftHand", XRHandJointID.Wrist },

        { "LeftHandThumb1", XRHandJointID.ThumbMetacarpal },
        { "LeftHandThumb2", XRHandJointID.ThumbProximal },
        { "LeftHandThumb3", XRHandJointID.ThumbDistal },
        { "LeftHandThumb4", XRHandJointID.ThumbTip },

        { "LeftHandIndex1", XRHandJointID.IndexProximal },
        { "LeftHandIndex2", XRHandJointID.IndexIntermediate },
        { "LeftHandIndex3", XRHandJointID.IndexDistal },
        { "LeftHandIndex4", XRHandJointID.IndexTip },

        { "LeftHandMiddle1", XRHandJointID.MiddleProximal },
        { "LeftHandMiddle2", XRHandJointID.MiddleIntermediate },
        { "LeftHandMiddle3", XRHandJointID.MiddleDistal },
        { "LeftHandMiddle4", XRHandJointID.MiddleTip },

        { "LeftHandRing1", XRHandJointID.RingProximal },
        { "LeftHandRing2", XRHandJointID.RingIntermediate },
        { "LeftHandRing3", XRHandJointID.RingDistal },
        { "LeftHandRing4", XRHandJointID.RingTip },

        { "LeftHandPinky1", XRHandJointID.LittleProximal },
        { "LeftHandPinky2", XRHandJointID.LittleIntermediate },
        { "LeftHandPinky3", XRHandJointID.LittleDistal },
        { "LeftHandPinky4", XRHandJointID.LittleTip },
    };

    // GUI code for the editor window
    void OnGUI()
    {
        GUILayout.Label("Mixamo Hand Mapper", EditorStyles.boldLabel);

        side = (Side)EditorGUILayout.EnumPopup("Side", side);

        driver = (MixamoHandDriverV2)EditorGUILayout.ObjectField(
            "Hand Driver",
            driver,
            typeof(MixamoHandDriverV2),
            true);

        mixamoRoot = (Transform)EditorGUILayout.ObjectField(
            "Mixamo Root",
            mixamoRoot,
            typeof(Transform),
            true);

        EditorGUILayout.Space();

        if (GUILayout.Button("Map Joints"))
        {
            if (driver == null)
            {
                Debug.LogError("Assign a MixamoHandDriverV2.");
                return;
            }

            if (mixamoRoot == null)
            {
                Debug.LogError("Assign the Mixamo root (usually mixamorig:Hips).");
                return;
            }

            MapJoints();
        }

        EditorGUILayout.Space();

        GUILayout.Label("Rotation Offset Tools", EditorStyles.boldLabel);

        if (GUILayout.Button("Set All Offsets X = 90"))
        {
            ApplyOffsetToAll(new Vector3(90, 0, 0));
        }

        if (GUILayout.Button("Set All Offsets X = -90"))
        {
            ApplyOffsetToAll(new Vector3(-90, 0, 0));
        }

        if (GUILayout.Button("Set All Offsets Y = 90"))
        {
            ApplyOffsetToAll(new Vector3(0, 90, 0));
        }

        if (GUILayout.Button("Set All Offsets Y = -90"))
        {
            ApplyOffsetToAll(new Vector3(0, -90, 0));
        }

        if (GUILayout.Button("Set All Offsets Z = 90"))
        {
            ApplyOffsetToAll(new Vector3(0, 0, 90));
        }

        if (GUILayout.Button("Set All Offsets Z = -90"))
        {
            ApplyOffsetToAll(new Vector3(0, 0, -90));
        }

        if (GUILayout.Button("Reset All Offsets"))
        {
            ApplyOffsetToAll(Vector3.zero);
        }
    }

    void MapJoints()
    {
        var allTransforms = mixamoRoot.GetComponentsInChildren<Transform>(true);

        var lookup = new Dictionary<string, Transform>();

        foreach (var t in allTransforms)
        {
            string cleanName = t.name
                .Replace("mixamorig:", "")
                .Replace("mixamorig6:", "");
                // for whatever reason some mixamo rigs have a number in the namespace, add it here!

            lookup[cleanName] = t;
        }

        driver.mappings.Clear();

        int mapped = 0;

        foreach (var pair in MixamoToJoint)
        {
            string boneName = side == Side.Right
                ? pair.Key.Replace("Left", "Right")
                : pair.Key;

            if (lookup.TryGetValue(boneName, out Transform bone))
            {
                driver.mappings.Add(new MixamoHandDriverV2.JointBoneMap
                {
                    jointId = pair.Value,
                    bone = bone,
                    rotationOffset = Vector3.zero
                });

                mapped++;
            }
            else
            {
                Debug.LogWarning($"Missing bone: {boneName}");
            }
        }

        EditorUtility.SetDirty(driver);

        Debug.Log($"Mapped {mapped} joints to {driver.name}");
    }

    void ApplyOffsetToAll(Vector3 offset)
    {
        if (driver == null)
        {
            Debug.LogError("Assign a MixamoHandDriver first.");
            return;
        }

        foreach (var mapping in driver.mappings)
        {
            mapping.rotationOffset = offset;
        }

        EditorUtility.SetDirty(driver);

        Debug.Log($"Applied offset {offset} to {driver.mappings.Count} mappings.");
    }


}
#endif
using UnityEngine;

// highly inspired by https://youtu.be/v47lmqfrQ9s?si=8F1J9X1SZq_eQaf0 

public class IKToXRRig : MonoBehaviour
{
    [Range(0, 1)]
    [SerializeField] private float turnSmoothness = 0.1f;

    [Header("Target Objects")]
    [SerializeField] private Transform VRMainCamera;
    [SerializeField] private Transform IKHeadTarget;
    [SerializeField] private Transform VRLeftHand;
    [SerializeField] private Transform IKLeftHandTarget;
    [SerializeField] private Transform VRRightHand;
    [SerializeField] private Transform IKRightHandTarget;


    [Header("Head Settings")]
    [SerializeField] private Vector3 headBodyPositionOffset;
    [SerializeField] private Vector3 headPositionOffset;
    [SerializeField] private Vector3 headRotationOffset;

    [Header("Left Hand Settings")]
    [SerializeField] private Vector3 leftHandPositionOffset;
    [SerializeField] private Vector3 leftHandRotationOffset;
    
    [Header("Right Hand Settings")]
    [SerializeField] private Vector3 rightHandPositionOffset;
    [SerializeField] private Vector3 rightHandRotationOffset;





    void LateUpdate()
    {
        transform.position = IKHeadTarget.position + headBodyPositionOffset;
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(0, VRMainCamera.eulerAngles.y, 0),
            turnSmoothness
        );

        IKHeadTarget.position = VRMainCamera.TransformPoint(headPositionOffset);
        IKHeadTarget.rotation = VRMainCamera.rotation * Quaternion.Euler(headRotationOffset);

        IKLeftHandTarget.position = VRLeftHand.TransformPoint(leftHandPositionOffset);
        IKLeftHandTarget.rotation = VRLeftHand.rotation * Quaternion.Euler(leftHandRotationOffset);

        IKRightHandTarget.position = VRRightHand.TransformPoint(rightHandPositionOffset);
        IKRightHandTarget.rotation = VRRightHand.rotation * Quaternion.Euler(rightHandRotationOffset);
    }
}
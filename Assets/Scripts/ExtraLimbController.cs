using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class ExtraLimbController : MonoBehaviour
{
    [Header("Thumb geometry (direct child of ThumbPivot)")]
    [SerializeField] private Transform thumbCapsule;
    [SerializeField] private bool swapAxes = false;
    [SerializeField] private bool enableKeyboard = true;

    [Header("Movement limits (degrees)")]
    public float flexionRange = -100f;
    public float abductionRange = 20f;
    [SerializeField, Min(1f)] private float rotationSpeed = 120f;

    private Quaternion restPose;
    private Vector3 flexionAxis;
    private Vector3 abductionAxis;
    private float flexion, abduction;
    private float targetFlexion, targetAbduction;

    private void Awake()
    {
        if (thumbCapsule == null)
            thumbCapsule = transform.Find("ThirdThumbCapsule");

        if (thumbCapsule == null || thumbCapsule.parent != transform)
        {
            Debug.LogError("Assign ThirdThumbCapsule, a direct child of ThumbPivot.", this);
            enabled = false;
            return;
        }

        restPose = transform.localRotation;

        // A standard Unity capsule extends along its own local Y axis.
        // Its X and Z axes therefore produce two independent bending motions.
        Quaternion capsuleRotation = thumbCapsule.localRotation;
        flexionAxis = capsuleRotation * (swapAxes ? Vector3.forward : Vector3.right);
        abductionAxis = capsuleRotation * (swapAxes ? Vector3.right : Vector3.forward);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (enableKeyboard && keyboard != null)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame) Flex();
            else if (keyboard.downArrowKey.wasPressedThisFrame) Extend();

            if (keyboard.leftArrowKey.wasPressedThisFrame) Inward();
            else if (keyboard.rightArrowKey.wasPressedThisFrame) Outward();

            if (keyboard.rKey.wasPressedThisFrame) ResetPose();
        }

        float step = Mathf.Max(1f, rotationSpeed) * Time.deltaTime;
        flexion = Mathf.MoveTowards(flexion, targetFlexion, step);
        abduction = Mathf.MoveTowards(abduction, targetAbduction, step);

        transform.localRotation = restPose
            * Quaternion.AngleAxis(abduction, abductionAxis)
            * Quaternion.AngleAxis(flexion, flexionAxis);
    }

    // Keyboard and future speech recognition share these same commands.
    public void Flex()    => targetFlexion = flexionRange;
    public void Extend()  => targetFlexion = 0f;
    public void Inward()  => targetAbduction = -abductionRange;
    public void Outward() => targetAbduction = abductionRange;

    public void ResetPose()
    {
        targetFlexion = 0f;
        targetAbduction = 0f;
    }
}

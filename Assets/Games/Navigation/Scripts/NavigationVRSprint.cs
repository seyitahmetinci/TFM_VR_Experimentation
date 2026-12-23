using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

/// <summary>
/// Analog sprint for Navigation VR: squeezing the left index trigger ramps move speed from the
/// configured DynamicMoveProvider base speed up to <see cref="sprintMaxSpeed"/>.
/// </summary>
[RequireComponent(typeof(DynamicMoveProvider))]
public class NavigationVRSprint : MonoBehaviour
{
    [SerializeField, Min(0f)]
    [Tooltip("Move speed at full left trigger squeeze.")]
    float sprintMaxSpeed = 6f;

    [SerializeField, Range(0f, 1f)]
    [Tooltip("Trigger values below this map to walk speed (no sprint).")]
    float triggerDeadzone = 0.1f;

    DynamicMoveProvider moveProvider;
    InputAction leftTriggerAction;
    float baseMoveSpeed;

    void Awake()
    {
        moveProvider = GetComponent<DynamicMoveProvider>();

        leftTriggerAction = new InputAction(
            name: "NavigationLeftTrigger",
            type: InputActionType.Value,
            binding: "<XRController>{LeftHand}/trigger");
    }

    void OnEnable()
    {
        baseMoveSpeed = moveProvider.moveSpeed;
        leftTriggerAction.Enable();
    }

    void OnDisable()
    {
        leftTriggerAction.Disable();

        // The move provider may already be destroyed when the whole rig is torn down
        if (moveProvider != null)
            moveProvider.moveSpeed = baseMoveSpeed;
    }

    void OnDestroy()
    {
        leftTriggerAction.Dispose();
    }

    void Update()
    {
        float squeeze = Mathf.InverseLerp(triggerDeadzone, 1f, leftTriggerAction.ReadValue<float>());
        moveProvider.moveSpeed = Mathf.Lerp(baseMoveSpeed, sprintMaxSpeed, squeeze);
    }
}

using UnityEngine;

// Closes the hand model when the player squeezes the grip and bends its index finger with the trigger.
// It sits on the controller that shows the hand and reads the same grip (Select) and trigger (Activate) values
// the toolkit already reads, so it works with any controller the rig supports.
public class HandInputAnimator : MonoBehaviour
{
    [Tooltip("The controller on this object. Empty = the one on this object.")]
    public UnityEngine.XR.Interaction.Toolkit.ActionBasedController controller;

    [Tooltip("How fast the fingers follow the buttons (per second). Higher = snappier.")]
    public float followSpeed = 20f;

    private static readonly int GripParameter = Animator.StringToHash("Grip");
    private static readonly int TriggerParameter = Animator.StringToHash("Trigger");

    private Animator handAnimator;
    private float grip;
    private float trigger;

    void Awake()
    {
        if (controller == null)
            controller = GetComponent<UnityEngine.XR.Interaction.Toolkit.ActionBasedController>();
    }

    void Update()
    {
        // The hand model is created by the controller when it starts, so it is looked for until it exists
        if (handAnimator == null)
            handAnimator = GetComponentInChildren<Animator>();

        if (handAnimator == null || controller == null) return;

        float gripTarget = ReadValue(controller.selectActionValue);
        float triggerTarget = ReadValue(controller.activateActionValue);

        float step = followSpeed * Time.deltaTime;
        grip = Mathf.MoveTowards(grip, gripTarget, step);
        trigger = Mathf.MoveTowards(trigger, triggerTarget, step);

        handAnimator.SetFloat(GripParameter, grip);
        handAnimator.SetFloat(TriggerParameter, trigger);
    }

    static float ReadValue(UnityEngine.InputSystem.InputActionProperty property)
    {
        var action = property.action;
        return action != null ? Mathf.Clamp01(action.ReadValue<float>()) : 0f;
    }
}

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

/// <summary>
/// Makes the controller vibrate with every shot of the guns on this same object (trigger and voice).
/// The vibration goes through OpenXR (the haptic player of the XR Interaction Toolkit), so it works with
/// the controllers of any headset that OpenXR supports, not only with one brand.
/// It is started by the shot event, after the bullet has left, so it does not change anything of the game.
/// The eye gun is not on the controller, so it does not make it vibrate.
/// </summary>
[RequireComponent(typeof(HapticImpulsePlayer))]
public class ShotHaptics : MonoBehaviour
{
    [Tooltip("How strong the vibration is, from 0 (nothing) to 1 (the strongest the controller can do).")]
    [Range(0f, 1f)]
    [SerializeField] private float strength = 1f;

    [Tooltip("How long the vibration lasts, in seconds. The motor of a controller needs a moment to reach full power, so a very short one feels weak.")]
    [SerializeField] private float seconds = 0.12f;

    private Gun[] guns;
    private HapticImpulsePlayer player;

    private void Awake()
    {
        guns = GetComponents<Gun>();
        player = GetComponent<HapticImpulsePlayer>();
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += OnFired;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= OnFired;
    }

    private void OnFired(GameObject bullet) => player.SendHapticImpulse(strength, seconds);
}

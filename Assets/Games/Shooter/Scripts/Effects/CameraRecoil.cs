using TFM.Shooter;
using UnityEngine;

/// <summary>
/// A small kick of the view with every shot (any gun of the rig): the camera tilts up quickly and comes back.
/// Only for the desktop rig, where there are no controllers to vibrate.
/// The mouse look sets the tilt of the camera in every frame, so the kick is added on top of it afterwards
/// (in LateUpdate). It is never stored in the mouse look, so the view always comes back to where the mouse left it.
/// It starts after the bullet has left, so the first shot is never affected.
/// </summary>
public class CameraRecoil : MonoBehaviour
{
    [Tooltip("The camera that is tilted (the one the mouse look moves up and down).")]
    [SerializeField] private Transform cameraToKick;

    [Tooltip("How far the view tilts up at the moment of the shot, in degrees.")]
    [SerializeField] private float kickDegrees = 1.5f;

    [Tooltip("Seconds the kick takes to reach its top.")]
    [SerializeField] private float kickSeconds = 0.03f;

    [Tooltip("Seconds the view takes to come back.")]
    [SerializeField] private float returnSeconds = 0.22f;

    private Gun[] guns;
    private ShotSwing swing;
    private Quaternion lastWritten = Quaternion.identity;
    private Quaternion lastKick = Quaternion.identity;
    private bool applied;

    private void Awake()
    {
        guns = transform.root.GetComponentsInChildren<Gun>(true);

        // The kick is the angle around the side axis; negative tilts the view up. A very short hold between the two moves
        swing = new ShotSwing(0f, -kickDegrees, kickSeconds, 0.01f, returnSeconds);
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += OnFired;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= OnFired;
        TakeOffKick();
    }

    private void OnFired(GameObject bullet) => swing.Shot();

    private void LateUpdate()
    {
        if (cameraToKick == null) return;

        // The mouse look wrote a new tilt this frame, or it did not run and our own last result is still there
        if (applied && IsExactly(cameraToKick.localRotation, lastWritten)) TakeOffKick();
        applied = false;

        if (!swing.IsMoving) return;

        swing.Advance(Time.deltaTime);
        lastKick = Quaternion.AngleAxis(swing.Angle, Vector3.right);
        cameraToKick.localRotation *= lastKick;
        lastWritten = cameraToKick.localRotation;
        applied = true;
    }

    // The operator == of Quaternion also accepts rotations that are almost the same, which is not enough here
    private static bool IsExactly(Quaternion a, Quaternion b) => a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;

    private void TakeOffKick()
    {
        if (!applied || cameraToKick == null) return;

        cameraToKick.localRotation *= Quaternion.Inverse(lastKick);
        applied = false;
    }
}

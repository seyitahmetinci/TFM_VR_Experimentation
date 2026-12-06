using TFM.Shooter;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Moves a part of the revolver (the hammer, the trigger) with every shot of any gun of the rig:
/// it waits in its rest pose, goes to the shot pose when the shot is fired, and goes back to rest.
/// The part is placed at the origin of the gun, not on its hinge, so it turns around the hinge
/// by moving as well as rotating.
/// </summary>
public class GunPartSwing : MonoBehaviour
{
    [FormerlySerializedAs("cockedDegrees")]
    [Tooltip("The angle while waiting for a shot. The pose of the model itself is 0.")]
    [SerializeField] private float restDegrees = -35f;

    [Tooltip("The angle at the moment of the shot.")]
    [SerializeField] private float shotDegrees = 0f;

    [FormerlySerializedAs("fallSeconds")]
    [Tooltip("Seconds it takes to go from rest to the shot pose.")]
    [SerializeField] private float toShotSeconds = 0.04f;

    [Tooltip("Seconds it stays in the shot pose.")]
    [SerializeField] private float holdSeconds = 0.05f;

    [FormerlySerializedAs("cockSeconds")]
    [Tooltip("Seconds it takes to go back to rest.")]
    [SerializeField] private float backSeconds = 0.16f;

    [Tooltip("A point on the hinge, in the space of this object.")]
    [SerializeField] private Vector3 hingePoint = new Vector3(0.0012f, 0.030f, -0.040f);

    [Tooltip("The direction of the hinge, in the space of this object. X goes from side to side.")]
    [SerializeField] private Vector3 hingeDirection = Vector3.right;

    private Gun[] guns;
    private ShotSwing swing;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        // The whole rig, because the guns are on different objects (the same as the shot effects)
        guns = transform.root.GetComponentsInChildren<Gun>(true);
        swing = new ShotSwing(restDegrees, shotDegrees, toShotSeconds, holdSeconds, backSeconds);
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;

        ApplyPose(); // it starts in the rest pose
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += OnFired;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= OnFired;
    }

    private void OnFired(GameObject bullet) => swing.Shot();

    private void Update()
    {
        if (!swing.IsMoving) return;

        swing.Advance(Time.deltaTime);
        ApplyPose();
    }

    private void ApplyPose()
    {
        Vector3 axis = startRotation * hingeDirection;
        Vector3 pivot = startPosition + startRotation * hingePoint;
        Quaternion turned = Quaternion.AngleAxis(swing.Angle, axis);

        transform.localPosition = pivot + turned * (startPosition - pivot);
        transform.localRotation = turned * startRotation;
    }
}

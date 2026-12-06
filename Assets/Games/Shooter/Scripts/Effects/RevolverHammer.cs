using TFM.Shooter;
using UnityEngine;

/// <summary>
/// Moves the revolver hammer with every shot (any gun of the rig): it waits pulled back, falls forward
/// when the shot is fired, and is pulled back again for the next one.
/// The hammer object is placed at the origin of the gun, not on its hinge, so it turns around the hinge
/// by moving as well as rotating.
/// </summary>
public class RevolverHammer : MonoBehaviour
{
    [Tooltip("The angle when the hammer is pulled back. The pose of the model (hammer forward) is 0. Negative leans the top of the hammer backwards.")]
    [SerializeField] private float cockedDegrees = -35f;

    [Tooltip("Seconds the hammer takes to fall forward.")]
    [SerializeField] private float fallSeconds = 0.04f;

    [Tooltip("Seconds it stays forward before it is pulled back.")]
    [SerializeField] private float holdSeconds = 0.05f;

    [Tooltip("Seconds it takes to pull it back.")]
    [SerializeField] private float cockSeconds = 0.16f;

    [Tooltip("A point on the hinge, in the space of this object. The hinge goes from side to side (X).")]
    [SerializeField] private Vector3 hingePoint = new Vector3(0.0012f, 0.030f, -0.040f);

    private Gun[] guns;
    private HammerSwing swing;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        // The whole rig, because the guns are on different objects (the same as the shot effects)
        guns = transform.root.GetComponentsInChildren<Gun>(true);
        swing = new HammerSwing(cockedDegrees, fallSeconds, holdSeconds, cockSeconds);
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;

        ApplyPose(); // it starts pulled back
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
        Vector3 hingeDirection = startRotation * Vector3.right;
        Vector3 pivot = startPosition + startRotation * hingePoint;
        Quaternion turned = Quaternion.AngleAxis(swing.Angle, hingeDirection);

        transform.localPosition = pivot + turned * (startPosition - pivot);
        transform.localRotation = turned * startRotation;
    }
}

using TFM.Shooter;
using UnityEngine;

/// <summary>
/// Turns the revolver cylinder by one chamber after every shot (any gun of the rig).
/// The cylinder object is placed at the origin of the gun, not on the line the chambers turn around,
/// so it turns around that line by moving as well as rotating.
/// </summary>
public class RevolverCylinder : MonoBehaviour
{
    [Tooltip("How many chambers the cylinder has; each shot turns it by one of them.")]
    [SerializeField] private int chambers = 7;

    [Tooltip("How fast the cylinder catches up with its turn. Higher is quicker.")]
    [SerializeField] private float settleSpeed = 18f;

    [Tooltip("A point on the line the chambers turn around, in the space of this object. The line points along the barrel (Z).")]
    [SerializeField] private Vector3 axisPoint = new Vector3(0.0005f, 0.0535f, 0f);

    private Gun[] guns;
    private CylinderTurn turn;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        // The whole rig, because the guns are on different objects (the same as the shot effects)
        guns = transform.root.GetComponentsInChildren<Gun>(true);
        turn = new CylinderTurn(chambers, settleSpeed);
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += OnFired;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= OnFired;
    }

    private void OnFired(GameObject bullet) => turn.Shot();

    private void Update()
    {
        if (!turn.IsTurning) return;

        turn.Advance(Time.deltaTime);
        ApplyTurn();
    }

    private void ApplyTurn()
    {
        Vector3 axisDirection = startRotation * Vector3.forward;
        Vector3 pivot = startPosition + startRotation * axisPoint;
        Quaternion turned = Quaternion.AngleAxis(turn.Angle, axisDirection);

        transform.localPosition = pivot + turned * (startPosition - pivot);
        transform.localRotation = turned * startRotation;
    }
}

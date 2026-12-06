using TFM.Shooter;
using UnityEngine;

/// <summary>
/// A shake of the view with every shot (any gun of the rig): the camera is pushed back along the way it looks,
/// springs forward past where it was, and wobbles a few times until it is still.
/// Only for the desktop rig, where there are no controllers to vibrate.
/// The world is far away, so moving the camera a few centimetres would hardly show; the view also widens a little
/// when the camera is pushed back and narrows when it springs forward, which makes the shake easy to see.
/// Neither of the two turns the camera, so the direction of the shots never changes.
/// It starts after the bullet has left, so the first shot is never affected.
/// When the shake is over, the camera is put back exactly as it was before it.
/// </summary>
public class CameraRecoil : MonoBehaviour
{
    [Tooltip("The camera that is shaken.")]
    [SerializeField] private Camera cameraToShake;

    [Tooltip("How far back the camera is pushed at first, in metres.")]
    [SerializeField] private float pushBackMetres = 0.05f;

    [Tooltip("How much wider the view gets at the moment of the biggest push, in degrees. It gets narrower by a part of it when the camera springs forward.")]
    [SerializeField] private float widenDegrees = 1.5f;

    [Tooltip("How many wobbles per second.")]
    [SerializeField] private float wobblesPerSecond = 9f;

    [Tooltip("How quickly the wobbles die out. Low gives many wobbles, high gives hardly any (between 0 and 1, not including them).")]
    [Range(0.05f, 0.95f)]
    [SerializeField] private float damping = 0.18f;

    private Gun[] guns;
    private RecoilSpring spring;
    private Vector3 restPosition;
    private float restFieldOfView;
    private bool shaking;

    private void Awake()
    {
        guns = transform.root.GetComponentsInChildren<Gun>(true);
        spring = new RecoilSpring(wobblesPerSecond, damping, pushBackMetres);
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += OnFired;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= OnFired;
        PutCameraBack();
    }

    private void OnFired(GameObject bullet) => spring.Shot();

    private void LateUpdate()
    {
        if (cameraToShake == null) return;
        if (!spring.IsMoving && !shaking) return;

        if (!shaking)
        {
            restPosition = cameraToShake.transform.localPosition;
            restFieldOfView = cameraToShake.fieldOfView;
            shaking = true;
        }

        spring.Advance(Time.deltaTime);

        if (!spring.IsMoving)
        {
            PutCameraBack();
            return;
        }

        // Back is the opposite of where the camera looks; the part of the push is 1 at the top of the first push
        float part = pushBackMetres > 0f ? spring.Offset / pushBackMetres : 0f;
        var cameraTransform = cameraToShake.transform;
        cameraTransform.localPosition = restPosition + cameraTransform.localRotation * (Vector3.back * spring.Offset);
        cameraToShake.fieldOfView = restFieldOfView + widenDegrees * part;
    }

    private void PutCameraBack()
    {
        if (!shaking || cameraToShake == null) return;

        cameraToShake.transform.localPosition = restPosition;
        cameraToShake.fieldOfView = restFieldOfView;
        shaking = false;
    }
}

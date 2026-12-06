using TFM.Shooter;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// A recoil of the view with every shot (any gun of the rig): the camera is pushed back along the way it looks
/// and returns to where it was. With the damping below 1 it also springs forward past where it was and wobbles.
/// Only for the desktop rig, where there are no controllers to vibrate.
/// The world is far away, so moving the camera a few centimetres would hardly show; the view also widens a little
/// when the camera is pushed back, which makes the recoil easy to see.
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

    [Tooltip("How much wider the view gets at the moment of the biggest push, in degrees. It follows the push, so it is narrower than normal if the camera springs forward.")]
    [SerializeField] private float widenDegrees = 1.5f;

    [FormerlySerializedAs("wobblesPerSecond")]
    [Tooltip("How quick the movement is. Higher is quicker. At 3.2 the push reaches its top after 0.05 s and the camera is back after about half a second.")]
    [SerializeField] private float speedHz = 3.2f;

    [Tooltip("1 pushes the camera back and returns it to where it was, without going forward past it. Lower than 1 adds a shake: it also springs forward and wobbles, more the lower it is.")]
    [Range(0.05f, 1f)]
    [SerializeField] private float damping = 1f;

    private Gun[] guns;
    private RecoilSpring spring;
    private Vector3 restPosition;
    private float restFieldOfView;
    private bool shaking;

    private void Awake()
    {
        guns = transform.root.GetComponentsInChildren<Gun>(true);
        spring = new RecoilSpring(speedHz, damping, pushBackMetres);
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

using UnityEngine;

public class ShotEffects : MonoBehaviour
{
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource shotSound;

    private Gun[] guns;

    private void Awake()
    {
        // The whole rig, because the eye gun is on its own object, next to the controller
        guns = transform.root.GetComponentsInChildren<Gun>(true);
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += PlayEffects;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= PlayEffects;
    }

    private void PlayEffects(GameObject bullet)
    {
        if (muzzleFlash != null) muzzleFlash.Play();
        if (shotSound != null) shotSound.Play();
        ShowTrail(bullet);
    }

    private void ShowTrail(GameObject bullet)
    {
        var trail = bullet.GetComponent<TrailRenderer>();
        if (trail == null) return;

        trail.Clear();
        trail.enabled = true;
    }
}
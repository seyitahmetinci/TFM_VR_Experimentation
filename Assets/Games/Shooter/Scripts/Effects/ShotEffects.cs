using UnityEngine;
public class ShotEffects : MonoBehaviour
{
    private Gun[] guns;

    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource shotSound;

    private void Awake()
    {
        guns = GetComponents<Gun>();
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
    }
}
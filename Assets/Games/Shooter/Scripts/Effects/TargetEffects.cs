using TFM.Shooter;
using UnityEngine;

[RequireComponent(typeof(ObjetivosManager))]
public class TargetEffects : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip missClip;
    [Tooltip("A short bright ding that plays together with the hit sound (nothing if empty)")]
    [SerializeField] private AudioClip hitDingClip;
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private ParticleSystem missParticles;
    private ObjetivosManager manager;

    private void Awake()
    {
        manager = GetComponent<ObjetivosManager>();
    }

    private void OnEnable()
    {
        manager.TargetDespawned += PlayEffects;
    }

    private void OnDisable()
    {
        manager.TargetDespawned -= PlayEffects;
    }

    private void PlayEffects(DespawnReason reason, Vector3 position)
    {
        PlaySound(reason);
        PlayParticles(reason, position);
    }

    private void PlaySound(DespawnReason reason)
    {
        var clip = reason == DespawnReason.Hit ? hitClip : missClip;
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);

        if (reason == DespawnReason.Hit && audioSource != null && hitDingClip != null)
            audioSource.PlayOneShot(hitDingClip);
    }

    private void PlayParticles(DespawnReason reason, Vector3 position)
    {
        var particles = reason == DespawnReason.Hit ? hitParticles : missParticles;
        if (particles == null) return;

        particles.transform.position = position;
        particles.Play();
    }
}
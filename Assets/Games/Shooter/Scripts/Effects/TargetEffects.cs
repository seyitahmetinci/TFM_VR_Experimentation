using TFM.Shooter;
using UnityEngine;

[RequireComponent(typeof(ObjetivosManager))]
public class TargetEffects : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip missClip;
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
    }

    private void PlayParticles(DespawnReason reason, Vector3 position)
    {
        var particles = reason == DespawnReason.Hit ? hitParticles : missParticles;
        if (particles == null) return;

        particles.transform.position = position;
        particles.Play();
    }
}
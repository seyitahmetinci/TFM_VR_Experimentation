using TFM.Shooter;
using UnityEngine;

[RequireComponent(typeof(ObjetivosManager))]
public class TargetEffects : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip missClip;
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
        var clip = reason == DespawnReason.Hit ? hitClip : missClip;
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }
}
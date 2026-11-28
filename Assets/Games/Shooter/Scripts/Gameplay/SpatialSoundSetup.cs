using TFM.Shooter;
using UnityEngine;

/// <summary>
/// Targets make a sound only in the spatial sound round.
/// </summary>
public class SpatialSoundSetup : MonoBehaviour
{
    [SerializeField] private AudioSource[] targetSounds;

    private void Awake()
    {
        bool spatialSoundVersion = SelectedShooterVersion.Current == ShooterVersion.SpatialSound;

        foreach (var source in targetSounds)
        {
            source.enabled = spatialSoundVersion;
        }

    }
}
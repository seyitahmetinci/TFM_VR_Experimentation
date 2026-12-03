using TFM.Shooter;
using UnityEngine;

/// <summary>
/// Every target makes a spawn sound. In the spatial sound round it comes from the target (3D),
/// so it shows where the target is. In the other rounds it is the same sound, played flat,
/// so it says a target appeared but not where.
/// </summary>
public class TargetSpawnSounds : MonoBehaviour
{
    private const float FullySpatial = 1f;
    private const float Flat = 0f;

    [SerializeField] private AudioSource[] targetSounds;

    [Tooltip("Volume of the flat sound, set to about the level the 3D sound has at the usual target distance (11 to 14 m).")]
    [SerializeField, Range(0f, 1f)] private float flatVolume = 0.5f;

    private void Awake()
    {
        bool spatialSoundVersion = SelectedShooterVersion.Current == ShooterVersion.SpatialSound;

        foreach (var source in targetSounds)
        {
            source.spatialBlend = spatialSoundVersion ? FullySpatial : Flat;
            if (!spatialSoundVersion) source.volume = flatVolume;
        }
    }
}

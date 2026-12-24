using System.Collections;
using TFM.Shooter;
using UnityEngine;

/// <summary>
/// Plays the sound of a target when it appears. In the spatial sound round it comes from the
/// target (3D), so it shows where the target is. In the other rounds it is the same sound,
/// played flat, so it says a target appeared but not where.
/// </summary>
public class TargetSpawnSounds : MonoBehaviour
{
    private const float FullySpatial = 1f;
    private const float Flat = 0f;
    private const float StartupSeconds = 1f;           // game time during which the round is still starting
    private const float SmoothFrameSeconds = 0.1f;     // a frame longer than this is still part of the start-up freeze

    [SerializeField] private ObjetivosManager manager;

    [Tooltip("The sound source on the target.")]
    [SerializeField] private AudioSource source;

    [Tooltip("Volume of the flat sound: the level the 3D sound has at the fixed target distance. With logarithmic rolloff that is the minimum distance of the source divided by the target distance (6 / 13 = 0.46).")]
    [SerializeField, Range(0f, 1f)] private float flatVolume = 0.46f;

    private void Awake()
    {
        bool spatialSoundVersion = SelectedShooterVersion.Current == ShooterVersion.SpatialSound;
        source.spatialBlend = spatialSoundVersion ? FullySpatial : Flat;
        if (!spatialSoundVersion) source.volume = flatVolume;
    }

    private void OnEnable()
    {
        manager.TargetSpawned += PlaySound;
    }

    private void OnDisable()
    {
        manager.TargetSpawned -= PlaySound;
    }

    private void PlaySound()
    {
        if (Time.timeSinceLevelLoad < StartupSeconds) StartCoroutine(PlayWhenRunningSmoothly());
        else source.Play();
    }

    // The rig and XR start while the first frames run, which can freeze the game for seconds.
    // Game time hardly moves then, but a sound started in it plays out in real time and is over
    // before anything is on screen, so the first target would appear without its sound.
    private IEnumerator PlayWhenRunningSmoothly()
    {
        do yield return null;
        while (Time.unscaledDeltaTime > SmoothFrameSeconds);

        if (source.gameObject.activeInHierarchy) source.Play();
    }
}

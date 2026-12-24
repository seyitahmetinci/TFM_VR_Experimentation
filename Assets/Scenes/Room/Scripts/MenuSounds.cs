using UnityEngine;

/// <summary>
/// The sounds of the Room menus: a soft tick when a button is pointed at, and a click when it is pressed.
/// One object in the scene holds the two clips, and every menu button asks it to play them
/// (the sound is flat, not placed in the room, so it sounds the same in the Desktop menu and in VR).
/// </summary>
public class MenuSounds : MonoBehaviour
{
    public static MenuSounds Instance { get; private set; }

    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.5f;

    private AudioSource source;

    private void Awake()
    {
        Instance = this;

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void PlayHover() => Play(hoverSound);

    public void PlayClick() => Play(clickSound);

    private void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}

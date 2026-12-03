using UnityEngine;

// The chosen game mode (Desktop or VR). It is saved in PlayerPrefs, which is how the next scene
// learns the choice: every scene has its own copy of this object.
public class GameSettings : MonoBehaviour
{
    private const string ModeKey = "game_mode";

    public static GameSettings Instance { get; private set; }
    public GameMode CurrentMode { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentMode = (GameMode)PlayerPrefs.GetInt(ModeKey, (int)GameMode.Desktop);
    }

    public void SetMode(GameMode mode)
    {
        CurrentMode = mode;
        PlayerPrefs.SetInt(ModeKey, (int)mode);
    }

    // True once a mode has been chosen (the game scenes install their rig at start only then)
    public bool HasSavedMode() => PlayerPrefs.HasKey(ModeKey);
}

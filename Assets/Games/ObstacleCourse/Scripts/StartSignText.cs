using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

/// <summary>
/// Puts the right controls on the start sign. The scene's own text is the keyboard one;
/// in the headset it is swapped for the text of the course version being played.
/// </summary>
[RequireComponent(typeof(LocalizeStringEvent))]
public class StartSignText : MonoBehaviour
{
    [Header("Headset controls, one per course version")]
    [SerializeField] private LocalizedString controllerVersion;
    [SerializeField] private LocalizedString teleportVersion;
    [SerializeField] private LocalizedString walkVersion;
    [SerializeField] private LocalizedString footWalkVersion;

    // Start, not Awake: the chosen mode is only known once every object has woken up
    private void Start()
    {
        if (GameSettings.Instance == null || GameSettings.Instance.CurrentMode != GameMode.VR) return;

        // The Room menu saves the chosen version under this key
        string version = PlayerPrefs.GetString("ObjectToActivate", "");

        GetComponent<LocalizeStringEvent>().StringReference = version switch
        {
            "V2_Teleport" => teleportVersion,
            "V3_Walk" => FootInput.Method == WalkMethod.ArmSwing ? walkVersion : footWalkVersion,
            _ => controllerVersion
        };
    }
}

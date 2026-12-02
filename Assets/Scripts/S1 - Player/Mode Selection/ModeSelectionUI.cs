using UnityEngine;
using UnityEngine.UI;

public class ModeSelectionUI : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject panel;           // ModeSelectPanel
    [SerializeField] private Button vrButton;            // VRButton (Button component)
    [SerializeField] private Button desktopButton;       // DesktopButton (Button component)
    [SerializeField] private SceneRigInstaller sceneRigInstaller;

    [Header("Optional")]
    [Tooltip("If you keep a minimal 'UI-only' XR Origin in the scene for pointing at the menu, drag it here to auto-destroy after selection.")]
    [SerializeField] private GameObject uiOnlyXROrigin;

    void OnEnable()
    {
        vrButton.onClick.AddListener(OnChooseVR);
        desktopButton.onClick.AddListener(OnChooseDesktop);
    }

    void OnDisable()
    {
        vrButton.onClick.RemoveListener(OnChooseVR);
        desktopButton.onClick.RemoveListener(OnChooseDesktop);
    }

    void Start()
    {
        // A mode was chosen before: apply it and spawn the rig.
        // The panel stays open so the participant can confirm or change the mode.
        if (GameSettings.Instance.HasSavedMode())
        {
            XRBootstrapper.Instance.ApplyMode(GameSettings.Instance.CurrentMode);
            sceneRigInstaller?.ForceInstallNow();
            panel.SetActive(true);
            return;
        }

        // First time: show the menu
        panel.SetActive(true);

        // Start XR TEMPORARILY so VR users can point at the UI before choosing.
        // (SceneRigInstaller will NOT spawn any gameplay rig yet, so no movement.)
        XRBootstrapper.Instance.ApplyMode(GameMode.VR);

        // Allow both device families while picking
        InputDeviceGate.EnableDesktop(true);
        InputDeviceGate.EnableXR(true);

        // Make sure desktop has a cursor while choosing
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void OnChooseVR() => Select(GameMode.VR);
    void OnChooseDesktop() => Select(GameMode.Desktop);

    void Select(GameMode mode)
    {
        GameSettings.Instance.SetMode(mode);

        // Only the chosen device family stays on; XR starts or stops to match
        InputDeviceGate.EnableDesktop(mode == GameMode.Desktop);
        InputDeviceGate.EnableXR(mode == GameMode.VR);
        XRBootstrapper.Instance.ApplyMode(mode);

        // If we had a temporary UI-only XR Origin, remove it now
        if (uiOnlyXROrigin != null) Destroy(uiOnlyXROrigin);

        // Hide menu, spawn correct rig
        panel.SetActive(false);
        sceneRigInstaller?.ForceInstallNow();

        // Desktop: lock the cursor again for the first-person controller
        if (mode == GameMode.Desktop)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}

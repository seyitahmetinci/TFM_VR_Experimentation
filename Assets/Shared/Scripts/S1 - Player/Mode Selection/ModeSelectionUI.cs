using UnityEngine;
using UnityEngine.UI;

// Mode screen of RoomScene: Desktop or VR is chosen every time, then the rig is installed
public class ModeSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;           // ModeSelectPanel
    [SerializeField] private Button vrButton;            // VRButton (Button component)
    [SerializeField] private Button desktopButton;       // DesktopButton (Button component)
    [SerializeField] private SceneRigInstaller sceneRigInstaller;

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
        panel.SetActive(true);

        // The mode is chosen with mouse and keyboard, even after a VR session
        InputDeviceGate.EnableDesktop(true);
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

        panel.SetActive(false);
        sceneRigInstaller.ForceInstallNow();

        // Desktop: lock the cursor again for the first-person controller
        if (mode == GameMode.Desktop)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}

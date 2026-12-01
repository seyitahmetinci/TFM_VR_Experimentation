using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginScreen : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField idInput;
    public Button okButton;
    public TextMeshProUGUI errorText;

    [Header("Flow")]
    public string nextSceneName = "RoomScene";

    [Header("Debug")]
    public bool enableDebug = true;

    private bool hasLoggedIn;

    void Awake()
    {
        // A previous VR run may have left the keyboard and mouse off
        InputDeviceGate.EnableDesktop(true);
    }

    void Start()
    {
        // Ensure cursor is unlocked for UI interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (errorText != null) errorText.text = "";

        // Pre-fill last ID if we have one
        if (ParticipantSession.Instance != null &&
            !string.IsNullOrEmpty(ParticipantSession.Instance.ParticipantId))
        {
            idInput.text = ParticipantSession.Instance.ParticipantId;
        }

        okButton.onClick.AddListener(OnOkClicked);
        idInput.onSubmit.AddListener((text) => OnOkClicked());
        idInput.ActivateInputField();
    }

    void OnOkClicked()
    {
        if (hasLoggedIn) return;

        if (enableDebug)
            Debug.Log("[LoginScreen] OnOkClicked called!");

        if (idInput == null)
        {
            Debug.LogError("[LoginScreen] idInput is NULL!");
            return;
        }

        string raw = idInput.text.Trim();
        Debug.Log($"[LoginScreen] Input text: '{raw}'");

        if (string.IsNullOrEmpty(raw))
        {
            Debug.Log("[LoginScreen] Input is empty, showing error");
            if (errorText != null)
                errorText.text = "Please enter a Participant ID.";
            return;
        }

        hasLoggedIn = true;

        if (ParticipantSession.Instance == null)
        {
            Debug.LogError("[LoginScreen] ParticipantSession.Instance is NULL!");
            // Try to find it
            var ps = FindFirstObjectByType<ParticipantSession>();
            if (ps != null)
            {
                Debug.Log("[LoginScreen] Found ParticipantSession, proceeding...");
                ps.SetParticipant(raw);
                ps.AppendLog("SessionStart");
            }
        }
        else
        {
            ParticipantSession.Instance.SetParticipant(raw);
            ParticipantSession.Instance.AppendLog("SessionStart");
        }

        Debug.Log($"[LoginScreen] Loading scene: {nextSceneName}");
        SceneManager.LoadScene(nextSceneName);
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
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

        // Ensure button is interactable and has listener
        if (okButton != null)
        {
            okButton.interactable = true;
            okButton.onClick.RemoveAllListeners();
            okButton.onClick.AddListener(OnOkClicked);

            if (enableDebug)
                Debug.Log($"[LoginScreen] Button '{okButton.name}' listener added. Interactable: {okButton.interactable}");
        }
        else
        {
            Debug.LogError("[LoginScreen] okButton is NULL! Please assign it in Inspector.");
        }

        // Use TMP_InputField's onSubmit event (fires when Enter is pressed while focused)
        if (idInput != null)
        {
            idInput.onSubmit.RemoveAllListeners();
            idInput.onSubmit.AddListener((text) =>
            {
                if (enableDebug)
                    Debug.Log($"[LoginScreen] Input field onSubmit fired with: {text}");
                OnOkClicked();
            });

            // Also use onEndEdit as backup
            idInput.onEndEdit.RemoveAllListeners();
            idInput.onEndEdit.AddListener((text) =>
            {
                // Only submit if Enter was pressed (not just clicking away)
                var keyboard = Keyboard.current;
                if (keyboard != null && (keyboard.enterKey.isPressed || keyboard.numpadEnterKey.isPressed))
                {
                    if (enableDebug)
                        Debug.Log($"[LoginScreen] Input field onEndEdit with Enter key: {text}");
                    OnOkClicked();
                }
            });

            if (enableDebug)
                Debug.Log("[LoginScreen] Input field submit listeners added");
        }

        idInput.ActivateInputField();
    }


    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        // Allow Enter key to submit (using NEW Input System)
        if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            if (enableDebug)
                Debug.Log("[LoginScreen] Enter key pressed - calling OnOkClicked");
            OnOkClicked();
        }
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

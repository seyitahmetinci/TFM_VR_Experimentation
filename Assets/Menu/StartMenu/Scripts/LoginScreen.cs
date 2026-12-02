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

        // The message comes from the localization table; the label is only shown after an empty OK
        errorText.gameObject.SetActive(false);

        // Pre-fill last ID if we have one
        if (ParticipantSession.Instance != null &&
            !string.IsNullOrEmpty(ParticipantSession.Instance.ParticipantId))
        {
            idInput.text = ParticipantSession.Instance.ParticipantId;
        }

        okButton.onClick.AddListener(OnOkClicked);
        idInput.onSubmit.AddListener((text) => OnOkClicked());
        idInput.onValueChanged.AddListener((text) => errorText.gameObject.SetActive(false));
        idInput.ActivateInputField();
    }

    void OnOkClicked()
    {
        if (hasLoggedIn) return;

        string raw = idInput.text.Trim();

        if (string.IsNullOrEmpty(raw))
        {
            errorText.gameObject.SetActive(true);
            return;
        }

        hasLoggedIn = true;

        ParticipantSession.Instance.SetParticipant(raw);
        ParticipantSession.Instance.AppendLog("SessionStart");

        Debug.Log($"[LoginScreen] Loading scene: {nextSceneName}");
        SceneManager.LoadScene(nextSceneName);
    }
}

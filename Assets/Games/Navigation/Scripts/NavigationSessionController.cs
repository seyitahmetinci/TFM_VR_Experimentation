using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

/// <summary>
/// Runs after RoomScene lobby: loading UI, activates chosen maze + guide mode, enables path manager,
/// then starts round 1 (guided). After goal: wait, round 2 same maze without guide.
/// Add this to NavigationScene; assign maze roots, guide mode roots, UI, and path manager.
/// </summary>
[DefaultExecutionOrder(-500)]
public class NavigationSessionController : MonoBehaviour
{
    public static NavigationSessionController Instance { get; private set; }

    /// <summary>When true, <see cref="NavigationPathManager"/> skips auto goal lookup in Start (session drives setup).</summary>
    public static bool SessionOwnsPathSetup { get; private set; }

    [Header("Maze roots (e.g. Maze1, Maze2, Maze3 — deactivate all others)")]
    public GameObject[] mazeRoots = new GameObject[3];

    [Header("Guide modes matching lobby: 0 Roadline, 1 Agent, 2 Verbal")]
    public GameObject[] guideModeRoots = new GameObject[3];

    [Header("Core")]
    public NavigationPathManager pathManager;
    public NavigationGameManager gameManager;
    public Transform playerTeleportPoint;

    [Header("Loading / feedback UI")]
    public GameObject loadingCanvasRoot;
    public TMP_Text loadingMessageText;
    public GameObject feedbackCanvasRoot;
    public TMP_Text feedbackMessageText;

    [Header("Timing")]
    public float roundCompleteMessageSeconds = 5f;
    public float betweenRoundsDelaySeconds = 0.5f;

    static readonly LocalizedString LoadingMessage = new LocalizedString("Text_Contens", "Nav_LoadingSettings");
    static readonly LocalizedString Round1DoneMessage = new LocalizedString("Text_Contens", "Nav_RoundDone");
    static readonly LocalizedString BetweenRoundsLoading = new LocalizedString("Text_Contens", "Nav_LoadingNextRound");
    static readonly LocalizedString Round2DoneMessage = new LocalizedString("Text_Contens", "Nav_SessionDone");

    int _lobbyGuideMode;
    int _lobbyMazeIndex;
    int _currentRound = 1;
    bool _sessionComplete;
    bool _waitingForGoal;

    void Awake()
    {
        Instance = this;
        SessionOwnsPathSetup = true;

        pathManager.enabled = false;
        loadingCanvasRoot.SetActive(false);
        feedbackCanvasRoot.SetActive(false);
    }

    void Start()
    {
        StartCoroutine(RunSession());
    }

    IEnumerator RunSession()
    {
        if (!NavigationLobbyPrefs.TryGet(out _lobbyGuideMode, out _lobbyMazeIndex))
        {
            Debug.LogWarning("NavigationSessionController: No lobby prefs from RoomScene — using maze 0, mode 0.");
            _lobbyGuideMode = 0;
            _lobbyMazeIndex = 0;
        }

        _lobbyGuideMode = Mathf.Clamp(_lobbyGuideMode, 0, guideModeRoots.Length - 1);
        _lobbyMazeIndex = Mathf.Clamp(_lobbyMazeIndex, 0, mazeRoots.Length - 1);

        NavigationParticipantLog.LogSessionStart(_lobbyGuideMode, _lobbyMazeIndex);

        yield return InitialLoadAndRound1();
    }

    IEnumerator InitialLoadAndRound1()
    {
        SetLoadingVisible(true, LoadingMessage.GetLocalizedString());

        DeactivateAll(mazeRoots);
        DeactivateAll(guideModeRoots);

        var maze = mazeRoots[_lobbyMazeIndex];
        maze.SetActive(true);

        yield return null;

        pathManager.limitSearchToSubtree = maze.transform;
        pathManager.assignGoalFromMazeExitTag = true;
        pathManager.goalPoint = null;
        pathManager.TryAssignGoalFromMazeExit();
        pathManager.enabled = true;
        if (!pathManager.gameObject.activeSelf)
            pathManager.gameObject.SetActive(true);

        guideModeRoots[_lobbyGuideMode].SetActive(true);

        yield return null;

        SetLoadingVisible(false, null);

        gameManager.BeginRoundTimer();
        _waitingForGoal = true;
    }

    static void DeactivateAll(GameObject[] roots)
    {
        foreach (var root in roots)
            root.SetActive(false);
    }

    /// <summary>Called from <see cref="GoalTrigger"/> instead of going straight to <see cref="NavigationGameManager"/>.</summary>
    public void NotifyGoalReached()
    {
        if (!_waitingForGoal || _sessionComplete)
            return;

        _waitingForGoal = false;
        StartCoroutine(OnGoalHandled());
    }

    IEnumerator OnGoalHandled()
    {
        if (_currentRound == 1)
        {
            gameManager.NotifyRoundGoalReached(1);

            SetFeedbackVisible(true, Round1DoneMessage.GetLocalizedString());
            yield return new WaitForSecondsRealtime(roundCompleteMessageSeconds);
            SetFeedbackVisible(false, null);

            yield return StartRound2Sequence();
        }
        else
        {
            gameManager.NotifyRoundGoalReached(2);

            SetFeedbackVisible(true, Round2DoneMessage.GetLocalizedString());
            _sessionComplete = true;
            yield return new WaitForSecondsRealtime(roundCompleteMessageSeconds);
            SetFeedbackVisible(false, null);

            gameManager.EndNavigationSession();
        }
    }

    IEnumerator StartRound2Sequence()
    {
        SetLoadingVisible(true, BetweenRoundsLoading.GetLocalizedString());

        // Desktop: freeze look/move before teleport so the player cannot rotate while we snap position & facing.
        PlayerReset.LockDesktopControls(true);

        DeactivateAll(guideModeRoots);

        // Back to the maze entry, so round 2 starts there and not inside the goal.
        PlayerReset.MoveTo(playerTeleportPoint);

        yield return null;

        yield return new WaitForSecondsRealtime(betweenRoundsDelaySeconds);

        // Restore desktop controls after facing is set, then remove the loading screen.
        PlayerReset.LockDesktopControls(false);

        SetLoadingVisible(false, null);

        _currentRound = 2;
        gameManager.BeginRoundTimer();
        _waitingForGoal = true;
    }

    void SetLoadingVisible(bool visible, string message)
    {
        loadingCanvasRoot.SetActive(visible);
        if (message != null)
            loadingMessageText.text = message;
    }

    void SetFeedbackVisible(bool visible, string message)
    {
        feedbackCanvasRoot.SetActive(visible);
        if (message != null)
            feedbackMessageText.text = message;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            SessionOwnsPathSetup = false;
        }
    }
}

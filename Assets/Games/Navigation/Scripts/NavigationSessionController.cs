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

    [Header("Optional: block locomotion while loading (XR / desktop roots)")]
    public GameObject[] disableWhileLoading = new GameObject[0];

    [Header("Goal trigger (round 1–2 reset)")]
    [Tooltip("Optional. Leave empty to use the first GoalTrigger under the active maze (recommended when each maze has its own exit). If set, this instance is used for all mazes (e.g. one shared test volume).")]
    public GoalTrigger goalTrigger;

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

        if (pathManager != null)
            pathManager.enabled = false;

        if (gameManager != null)
            gameManager.enabled = false;

        if (loadingCanvasRoot != null)
            loadingCanvasRoot.SetActive(false);
        if (feedbackCanvasRoot != null)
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

        _lobbyGuideMode = Mathf.Clamp(_lobbyGuideMode, 0, guideModeRoots.Length > 0 ? guideModeRoots.Length - 1 : 0);
        _lobbyMazeIndex = Mathf.Clamp(_lobbyMazeIndex, 0, mazeRoots.Length > 0 ? mazeRoots.Length - 1 : 0);

        NavigationParticipantLog.LogSessionStart(_lobbyGuideMode, _lobbyMazeIndex);

        yield return InitialLoadAndRound1();
    }

    IEnumerator InitialLoadAndRound1()
    {
        SetLoadingVisible(true, LoadingMessage.GetLocalizedString());
        SetBlocking(true);

        DeactivateAllMazes();
        DeactivateAllGuideModes();

        var maze = mazeRoots[_lobbyMazeIndex];
        if (maze != null)
            maze.SetActive(true);

        yield return null;

        if (pathManager != null)
        {
            pathManager.limitSearchToSubtree = maze != null ? maze.transform : null;
            pathManager.assignGoalFromMazeExitTag = true;
            pathManager.goalPoint = null;
            pathManager.TryAssignGoalFromMazeExit();
            pathManager.enabled = true;
            if (!pathManager.gameObject.activeSelf)
                pathManager.gameObject.SetActive(true);
        }

        if (GetGoalTriggerForActiveMaze() == null)
            Debug.LogWarning(
                "NavigationSessionController: No GoalTrigger for this maze. " +
                "Add a Box/Sphere trigger + GoalTrigger on the exit inside each maze (same object as MazeExit is fine), " +
                "or assign the optional 'goalTrigger' field for a shared volume.");

        ActivateGuideForLobbySelection();

        yield return null;

        SetLoadingVisible(false, null);
        SetBlocking(false);

        if (gameManager != null)
        {
            gameManager.enabled = true;
            gameManager.BeginRoundTimer();
        }

        _waitingForGoal = true;
    }

    void DeactivateAllMazes()
    {
        foreach (var m in mazeRoots)
            if (m != null)
                m.SetActive(false);
    }

    void DeactivateAllGuideModes()
    {
        foreach (var g in guideModeRoots)
            if (g != null)
                g.SetActive(false);
    }

    void ActivateGuideForLobbySelection()
    {
        if (_lobbyGuideMode < 0 || _lobbyGuideMode >= guideModeRoots.Length)
            return;
        var go = guideModeRoots[_lobbyGuideMode];
        if (go != null)
            go.SetActive(true);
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
            if (gameManager != null)
                gameManager.NotifyRoundGoalReached(1);

            SetFeedbackVisible(true, Round1DoneMessage.GetLocalizedString());
            yield return new WaitForSecondsRealtime(roundCompleteMessageSeconds);
            SetFeedbackVisible(false, null);

            yield return StartRound2Sequence();
        }
        else if (_currentRound == 2)
        {
            if (gameManager != null)
                gameManager.NotifyRoundGoalReached(2);

            SetFeedbackVisible(true, Round2DoneMessage.GetLocalizedString());
            _sessionComplete = true;
            yield return new WaitForSecondsRealtime(roundCompleteMessageSeconds);
            SetFeedbackVisible(false, null);

            if (gameManager != null)
                gameManager.EndNavigationSession();
        }
    }

    IEnumerator StartRound2Sequence()
    {
        SetLoadingVisible(true, BetweenRoundsLoading.GetLocalizedString());
        SetBlocking(true);

        // Desktop: freeze look/move before teleport so the player cannot rotate while we snap position & facing.
        PlayerReset.LockDesktopControls(true);

        DeactivateAllGuideModes();

        // Move player out of the goal before toggling the trigger; avoids instant overlap bugs
        // and ensures round 2 starts from the maze entry.
        PlayerReset.MoveTo(playerTeleportPoint);

        yield return null;

        var gt = GetGoalTriggerForActiveMaze();
        if (gt != null)
            gt.ResetTriggerForAnotherPass();
        else
            Debug.LogWarning("NavigationSessionController: No GoalTrigger for round 2 — add one under the active maze (or assign 'goalTrigger').");

        yield return new WaitForSecondsRealtime(betweenRoundsDelaySeconds);

        // Restore desktop controls after facing is set, then remove loading / blocking.
        PlayerReset.LockDesktopControls(false);

        SetLoadingVisible(false, null);
        SetBlocking(false);

        _currentRound = 2;
        if (gameManager != null)
            gameManager.BeginRoundTimer();

        _waitingForGoal = true;

        if (gt != null)
            gt.RefreshOverlapWithPlayer();
    }

    const string MazeExitTag = "MazeExit";

    /// <summary>
    /// Manual <see cref="goalTrigger"/> overrides. Otherwise finds the <see cref="GoalTrigger"/> under
    /// whichever <see cref="mazeRoots"/> entry is <b>actually active</b> (not only the lobby index).
    /// Prefers the component on the object tagged <see cref="MazeExitTag"/> when you have several triggers.
    /// </summary>
    GoalTrigger GetGoalTriggerForActiveMaze()
    {
        if (goalTrigger != null)
            return goalTrigger;

        var maze = FindActiveMazeRoot();
        if (maze == null)
            return null;

        return FindGoalTriggerUnderMaze(maze);
    }

    /// <summary>Uses hierarchy truth: the enabled maze among <see cref="mazeRoots"/>.</summary>
    GameObject FindActiveMazeRoot()
    {
        GameObject found = null;
        foreach (var m in mazeRoots)
        {
            if (m == null || !m.activeInHierarchy)
                continue;
            if (found != null)
                Debug.LogWarning(
                    "NavigationSessionController: Multiple maze roots are active; using '" + found.name + "' for GoalTrigger. Deactivate other mazes.");
            else
                found = m;
        }

        if (found != null)
            return found;

        if (_lobbyMazeIndex >= 0 && _lobbyMazeIndex < mazeRoots.Length && mazeRoots[_lobbyMazeIndex] != null)
            return mazeRoots[_lobbyMazeIndex];

        return null;
    }

    static GoalTrigger FindGoalTriggerUnderMaze(GameObject mazeRoot)
    {
        var all = mazeRoot.GetComponentsInChildren<GoalTrigger>(true);
        if (all == null || all.Length == 0)
            return null;

        foreach (var gt in all)
        {
            if (gt != null && gt.CompareTag(MazeExitTag))
                return gt;
        }

        return all[0];
    }

    void SetLoadingVisible(bool vis, string msg)
    {
        if (loadingCanvasRoot != null)
            loadingCanvasRoot.SetActive(vis);
        if (loadingMessageText != null && msg != null)
            loadingMessageText.text = msg;
    }

    void SetFeedbackVisible(bool vis, string msg)
    {
        if (feedbackCanvasRoot != null)
            feedbackCanvasRoot.SetActive(vis);
        if (feedbackMessageText != null && msg != null)
            feedbackMessageText.text = msg;
    }

    void SetBlocking(bool block)
    {
        foreach (var go in disableWhileLoading)
            if (go != null)
                go.SetActive(!block);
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

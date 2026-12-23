using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

/// <summary>
/// Runs after the RoomScene lobby: shows the loading screen, builds this run's random maze, starts the chosen
/// guide and runs round 1 (guided). After the goal, round 2 is played in the same maze without the guide.
/// Add this to NavigationScene; assign the maze builder, guide mode roots, UI and path manager.
/// </summary>
[DefaultExecutionOrder(-500)]
public class NavigationSessionController : MonoBehaviour
{
    public static NavigationSessionController Instance { get; private set; }

    [Header("Maze")]
    [SerializeField] MazeBuilder mazeBuilder;
    [SerializeField] MazeLayoutSettings mazeSettings = new MazeLayoutSettings();
    [Tooltip("0 = a new random maze every run. Type the seed of a logged run to play that maze again.")]
    [SerializeField] int replaySeed;

    [Header("Guide modes matching lobby: 0 Roadline, 1 Agent, 2 Verbal")]
    public GameObject[] guideModeRoots = new GameObject[3];

    [Header("Core")]
    public NavigationPathManager pathManager;
    public NavigationGameManager gameManager;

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

    int lobbyGuideMode;
    int currentRound = 1;
    bool sessionComplete;
    bool waitingForGoal;

    void Awake()
    {
        Instance = this;

        loadingCanvasRoot.SetActive(false);
        feedbackCanvasRoot.SetActive(false);
    }

    void Start()
    {
        StartCoroutine(RunSession());
    }

    IEnumerator RunSession()
    {
        if (!NavigationLobbyPrefs.TryGet(out lobbyGuideMode))
        {
            Debug.LogWarning("NavigationSessionController: No lobby prefs from RoomScene — using guide mode 0.");
            lobbyGuideMode = 0;
        }

        lobbyGuideMode = Mathf.Clamp(lobbyGuideMode, 0, guideModeRoots.Length - 1);

        SetLoadingVisible(true, LoadingMessage.GetLocalizedString());
        DeactivateAll(guideModeRoots);

        // Let the loading screen show before the maze is built
        yield return null;

        // The maze is built once: round 2 is played in the same maze
        int seed = replaySeed != 0 ? replaySeed : Random.Range(100000, 1000000);
        MazeLayout maze = MazeLayoutGenerator.Generate(seed, mazeSettings);
        mazeBuilder.Build(maze);
        pathManager.startPoint = mazeBuilder.StartPoint;
        pathManager.goalPoint = mazeBuilder.ExitPoint;

        NavigationParticipantLog.LogSessionStart(lobbyGuideMode, seed);

        // The rig is spawned a moment after the scene loads
        yield return new WaitUntil(() => GameObject.FindGameObjectWithTag("Player") != null);

        // The guide goes first, so it is not standing on the player when they arrive at the start
        guideModeRoots[lobbyGuideMode].SetActive(true);

        yield return null;

        PlayerReset.LockDesktopControls(true);
        PlayerReset.MoveTo(mazeBuilder.StartPoint);

        yield return null;

        PlayerReset.LockDesktopControls(false);
        SetLoadingVisible(false, null);

        gameManager.BeginSession(lobbyGuideMode, maze);
        gameManager.BeginRoundTimer();
        waitingForGoal = true;
    }

    static void DeactivateAll(GameObject[] roots)
    {
        foreach (var root in roots)
            root.SetActive(false);
    }

    /// <summary>Called from <see cref="GoalTrigger"/> instead of going straight to <see cref="NavigationGameManager"/>.</summary>
    public void NotifyGoalReached()
    {
        if (!waitingForGoal || sessionComplete)
            return;

        waitingForGoal = false;
        StartCoroutine(OnGoalHandled());
    }

    IEnumerator OnGoalHandled()
    {
        if (currentRound == 1)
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
            sessionComplete = true;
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
        PlayerReset.MoveTo(mazeBuilder.StartPoint);

        yield return null;

        yield return new WaitForSecondsRealtime(betweenRoundsDelaySeconds);

        // Restore desktop controls after facing is set, then remove the loading screen.
        PlayerReset.LockDesktopControls(false);

        SetLoadingVisible(false, null);

        currentRound = 2;
        gameManager.BeginRoundTimer();
        waitingForGoal = true;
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
            Instance = null;
    }
}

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
    [SerializeField] private GameObject[] guideModeRoots = new GameObject[3];

    [Header("Core")]
    [SerializeField] private NavigationPathManager pathManager;
    [SerializeField] private NavigationGameManager gameManager;

    [Header("Loading screen")]
    [SerializeField] private GameObject loadingCanvasRoot;
    [SerializeField] private TMP_Text loadingMessageText;

    [Header("Timing")]
    [SerializeField] private float roundCompleteMessageSeconds = 2f;

    static readonly LocalizedString LoadingMessage = new LocalizedString("Text_Contens", "Nav_LoadingSettings");
    static readonly LocalizedString Round1DoneMessage = new LocalizedString("Text_Contens", "Nav_RoundDone");
    static readonly LocalizedString Round2DoneMessage = new LocalizedString("Text_Contens", "Nav_SessionDone");
    static readonly LocalizedString DesktopInstructions = new LocalizedString("PlatformGameHint", "NavDesktopControls");
    static readonly LocalizedString VrInstructions = new LocalizedString("PlatformGameHint", "NavVRControls");

    int lobbyGuideMode;
    int currentRound = 1;
    bool sessionComplete;
    bool waitingForGoal;

    void Awake()
    {
        Instance = this;

        loadingCanvasRoot.SetActive(false);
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

        // Before the logger starts its session on the first frame
        NavigationRunLabels.Apply(lobbyGuideMode);

        SetLoadingVisible(true, LoadingMessage.GetLocalizedString());
        DeactivateAll(guideModeRoots);

        // Let the loading screen show before the maze is built
        yield return null;

        // The maze is built once: round 2 is played in the same maze
        int seed = replaySeed != 0 ? replaySeed : Random.Range(100000, 1000000);
        MazeLayout maze = MazeLayoutGenerator.Generate(seed, mazeSettings);
        mazeBuilder.Build(maze);
        ShowInstructions();
        pathManager.startPoint = mazeBuilder.StartPoint;
        pathManager.goalPoint = mazeBuilder.ExitPoint;

        NavigationParticipantLog.LogSessionStart(lobbyGuideMode, seed);

        // The rig is spawned a moment after the scene loads
        yield return new WaitUntil(() => GameObject.FindGameObjectWithTag("Player") != null);

        // The guide goes first, so it is not standing on the player when they arrive at the start
        guideModeRoots[lobbyGuideMode].SetActive(true);

        yield return null;

        PlayerReset.LockDesktopControls(true);
        PlayerReset.MoveTo(mazeBuilder.StartPoint.position, mazeBuilder.StartFacing);

        yield return null;

        PlayerReset.LockDesktopControls(false);
        SetLoadingVisible(false, null);

        gameManager.BeginSession(lobbyGuideMode, maze, pathManager.GetPathCorners());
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

            ShowGoalMessage(Round1DoneMessage);
            yield return new WaitForSecondsRealtime(roundCompleteMessageSeconds);
            HideGoalMessage();

            yield return StartRound2Sequence();
        }
        else
        {
            gameManager.NotifyRoundGoalReached(2);

            ShowGoalMessage(Round2DoneMessage);
            sessionComplete = true;

            // The next scene loads in the background while the message is read, so the game never freezes
            gameManager.PreloadGameOver();
            yield return new WaitForSecondsRealtime(roundCompleteMessageSeconds);
            yield return new WaitUntil(() => gameManager.GameOverReady);

            // The message stays up until GameOver takes its place
            gameManager.EndNavigationSession();
        }
    }

    IEnumerator StartRound2Sequence()
    {
        // Nothing has to load: round 2 is the same maze, so the player is simply taken back to the start.
        // Desktop: freeze look/move before the teleport so the player cannot rotate while we snap position & facing.
        PlayerReset.LockDesktopControls(true);

        DeactivateAll(guideModeRoots);

        // Back to the maze entry, so round 2 starts there and not inside the goal.
        PlayerReset.MoveTo(mazeBuilder.StartPoint.position, mazeBuilder.StartFacing);

        yield return null;

        // Restore desktop controls after facing is set
        PlayerReset.LockDesktopControls(false);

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

    /// <summary>The controls on the plaque at the start: the keys on the desktop, the controllers in VR.</summary>
    void ShowInstructions()
    {
        WallPlaque plaque = mazeBuilder.StartPlaque;
        if (plaque == null)
            return;

        bool vr = GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.VR;
        plaque.SetText(vr ? VrInstructions : DesktopInstructions);
    }

    void ShowGoalMessage(LocalizedString message)
    {
        WallPlaque plaque = mazeBuilder.ExitPlaque;
        if (plaque == null)
            return;

        plaque.SetText(message, bigFirstLine: true);
        plaque.Show();
    }

    void HideGoalMessage()
    {
        if (mazeBuilder.ExitPlaque != null)
            mazeBuilder.ExitPlaque.Hide();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}

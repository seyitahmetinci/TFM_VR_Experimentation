using System;
using TFM.Shooter;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class Countdown : MonoBehaviour
{
    private const string GameOverScene = "GameOverScene";

    [FormerlySerializedAs("tiempo")]
    [SerializeField] private float roundSeconds = 60f;
    public event Action<int> SecondChanged;

    private RoundTimer timer;

    private void OnEnable()
    {
        timer = new RoundTimer(roundSeconds);
        timer.SecondChanged += OnSecondChanged;
        timer.Finished += EndShooterSession;
    }

    private void Update()
    {
        timer.Tick(Time.deltaTime);
    }

    private void OnSecondChanged(int secondsLeft)
    {
        SecondChanged?.Invoke(secondsLeft);
    }

    private void EndShooterSession()
    {
        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousScene = SceneManager.GetActiveScene().name;
            SceneTracker.Instance.PreviousGame = GameType.Shooter;
            int score = ObjetivosManager.Instance != null ? ObjetivosManager.Instance.Score : 0;
            SceneTracker.Instance.SetShooterResults(score);
        }

        SceneManager.LoadScene(GameOverScene);
    }
}

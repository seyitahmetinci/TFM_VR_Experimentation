using System;
using TFM.Shooter;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Countdown : MonoBehaviour
{
    private const string GameOverScene = "GameOverScene";
    [SerializeField] private float tiempo = 60f;
    public event Action<int> SecondChanged;

    private RoundTimer _timer;

    private void OnEnable()
    {
        _timer = new RoundTimer(tiempo);
        _timer.SecondChanged += OnSecondChanged;
        _timer.Finished += EndShooterSession;
    }

    private void Update()
    {
        _timer.Tick(Time.deltaTime);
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
            int score = ObjetivosManager.Instance != null ? ObjetivosManager.Instance.Score : 0;
            SceneTracker.Instance.SetShooterResults(score);
        }

        SceneManager.LoadScene(GameOverScene);
    }
}

using UnityEngine;
using TMPro;

/// <summary>
/// Times the run and shows it as mm:ss on the board. EndGameTeleport stops it at the finish line.
/// </summary>
public class Cronometer : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    private float tiempo;
    private int shownSeconds = -1;
    private bool contando = true;

    void Update()
    {
        if (!contando) return;

        tiempo += Time.deltaTime;

        // The text only changes once per second, so it is only rewritten then
        int totalSeconds = Mathf.FloorToInt(tiempo);
        if (totalSeconds == shownSeconds) return;

        shownSeconds = totalSeconds;
        textoTiempo.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    public void DetenerCronometro()
    {
        contando = false;

        // Write the end of the course to the log
        if (ObstacleCourseLogger.Instance != null)
        {
            ObstacleCourseLogger.Instance.LogCompletarCurso(tiempo);
        }

        // Save the results in SceneTracker (for the Game Over screen)
        if (SceneTracker.Instance != null && ObstacleCourseLogger.Instance != null)
        {
            // Success rate: the one attempt that reached the end, out of all attempts (falls + that one)
            int totalIntentos = ObstacleCourseLogger.Instance.numeroReiniciosPorCaida + 1;
            float successRate = (1.0f / totalIntentos) * 100;
            SceneTracker.Instance.SetObstacleCourseResults(tiempo, successRate);
        }
    }
}

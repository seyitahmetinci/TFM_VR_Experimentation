using UnityEngine;
using System.IO;
using System;

public class ObstacleCourseLogger : MonoBehaviour
{
    public static ObstacleCourseLogger Instance;

    // The Obstacle Course folder inside the log folder
    public const string LogSubfolder = "2-PlatformSceneLogs";

    [Header("Log Configuration")]
    public string nombreArchivoLogs = "ObstacleCourse";
    public string nombrePlayer = "Player";
    public string path;
    private float tiempoInicio;
    private int numeroIntentos = 0;
    public int numeroReiniciosPorCaida = 0;

    // The serialized 'path' field can hold a stale value from the scene (a directory), and Unity
    // calls OnApplicationFocus/OnApplicationPause before Start(). Only write once CrearArchivoLog()
    // has set a real file path.
    private bool logReady = false;

    // A second file for this run only, with the participant ID, date and time in its name.
    // The shared file above does not say whose lines are whose.
    private string runPath;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CrearArchivoLog();
        LogInicioJuego();
        ObstacleCourseRunRecord.Write();
    }

    public void CrearArchivoLog()
    {
        string folder = LogFolder.Get(LogSubfolder);
        path = Path.Combine(folder, nombreArchivoLogs + "-log.txt");
        Debug.Log("Log file path: " + path);

        try
        {
            Directory.CreateDirectory(folder);

            if (!File.Exists(path))
            {
                string header = "=== OBSTACLE COURSE LOG ===\n";
                header += $"Session started: {DateTime.Now}\n";
                header += $"Player: {nombrePlayer}\n";
                header += "=====================================\n\n";
                
                File.WriteAllText(path, header);
                Debug.Log("Log file creado en: " + path);
            }
            else
            {
                Debug.Log("Log file ya existe en: " + path);
            }

            logReady = true;
            CreateRunFile(folder);
        }
        catch (Exception ex)
        {
            Debug.LogError("Error al crear el log: " + ex.Message);
        }
    }

    private void CreateRunFile(string folder)
    {
        ParticipantSession session = ParticipantSession.Instance;
        string id = session != null && !string.IsNullOrEmpty(session.ParticipantId) ? session.ParticipantId : "Unknown";
        DateTime now = DateTime.Now;

        string file = Path.Combine(folder, $"ObstacleCourse({id})-{now:yyyyMMdd-HHmmss}-log.txt");
        File.WriteAllText(file,
            $"Participant: {id}\n" +
            $"Run started: {now:G}\n" +
            "=====================================\n\n");
        runPath = file;
    }

    public void LogInicioJuego()
    {
        tiempoInicio = Time.time;
        numeroIntentos++;
        
        string logEntry = $"[{DateTime.Now:HH:mm:ss}] GAME START - Attempt #{numeroIntentos}\n";
        AppendToLog(logEntry);
    }

    public void LogCaidaYReinicio(Vector3 posicionCaida)
    {
        numeroReiniciosPorCaida++;
        float tiempoTranscurrido = Time.time - tiempoInicio;
        
        string logEntry = $"[{DateTime.Now:HH:mm:ss}] PLAYER FELL - Reset #{numeroReiniciosPorCaida}\n";
        logEntry += $"  - Fall position: {posicionCaida}\n";
        logEntry += $"  - Time before fall: {tiempoTranscurrido:F2} seconds\n";
        logEntry += $"  - Returned to start\n\n";
        
        AppendToLog(logEntry);
    }

    public void LogCompletarCurso(float tiempoFinal)
    {
        int totalIntentos = numeroReiniciosPorCaida + 1; // Las caídas + el intento exitoso
        float successRate = (1.0f / totalIntentos) * 100;
        
        string logEntry = $"[{DateTime.Now:HH:mm:ss}] COURSE COMPLETED!\n";
        logEntry += $"  - Final time: {tiempoFinal:F2} seconds\n";
        logEntry += $"  - Total attempts: {totalIntentos}\n";
        logEntry += $"  - Total falls: {numeroReiniciosPorCaida}\n";
        logEntry += $"  - Success rate: {successRate:F1}%\n";
        logEntry += "=====================================\n\n";
        
        AppendToLog(logEntry);
    }

    private void AppendToLog(string content)
    {
        if (!logReady) return;

        try
        {
            if (!string.IsNullOrEmpty(path))
            {
                File.AppendAllText(path, content);
                Debug.Log("Log entry added: " + content.Trim());
            }

            if (runPath != null) File.AppendAllText(runPath, content);
        }
        catch (Exception ex)
        {
            Debug.LogError("Error al escribir en el log: " + ex.Message);
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            AppendToLog($"[{DateTime.Now:HH:mm:ss}] APPLICATION PAUSED\n");
        }
        else
        {
            AppendToLog($"[{DateTime.Now:HH:mm:ss}] APPLICATION RESUMED\n");
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            AppendToLog($"[{DateTime.Now:HH:mm:ss}] APPLICATION LOST FOCUS\n");
        }
        else
        {
            AppendToLog($"[{DateTime.Now:HH:mm:ss}] APPLICATION GAINED FOCUS\n");
        }
    }
} 
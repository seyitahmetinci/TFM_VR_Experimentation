using UnityEngine;
using System.IO;
using System;

public class ObstacleCourseLogger : MonoBehaviour
{
    public static ObstacleCourseLogger Instance;

    // The Obstacle Course folder inside the log folder
    public const string LogSubfolder = "2-PlatformSceneLogs";

    private float tiempoInicio;
    private int numeroIntentos = 0;
    public int numeroReiniciosPorCaida = 0;

    // Unity calls OnApplicationFocus/OnApplicationPause before Start(). Only write once the file of this run exists.
    private bool logReady = false;

    // The log file of this run, with the participant ID, date and time in its name (see RunLogFile)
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
        DateTime now = DateTime.Now;
        string file = Path.Combine(folder, RunLogFile.NameFor("ObstacleCourse", now));
        Debug.Log("Log file path: " + file);

        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(file,
                $"Participant: {RunLogFile.ParticipantId()}\n" +
                $"Run started: {now:G}\n" +
                "=====================================\n\n");

            runPath = file;
            logReady = true;
            ParticipantLogBlock.WriteStart("Obstacle Course", RunLogFile.Version(), Path.GetFileName(file),
                ObstacleCourseRunRecord.WalkingMethodName());
        }
        catch (Exception ex)
        {
            Debug.LogError("Error al crear el log: " + ex.Message);
        }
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
            File.AppendAllText(runPath, content);
            Debug.Log("Log entry added: " + content.Trim());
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
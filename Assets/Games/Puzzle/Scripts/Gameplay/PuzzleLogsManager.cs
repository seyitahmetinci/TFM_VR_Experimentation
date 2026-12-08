using System;
using System.IO;
using TFM.Puzzle;
using UnityEngine;

/// <summary>
/// The Puzzle log of the scene. What is written, and when, is decided by <see cref="PuzzleLogger"/> (plain C#);
/// this component gives it the time, checks the names it is given, and appends the lines to the log file.
/// The method names stay in Spanish because the stands, the grabbers and the check button call them.
/// </summary>
public class PuzzleLogsManager : MonoBehaviour
{
    public static PuzzleLogsManager Instance;

    [Header("Configuración de Logs")]
    public string nombreArchivoLogs = "puzzle-game";
    [Tooltip("Ruta donde guardar los logs. Si está vacío, se guarda en Assets/")]
    public string rutaCustomLogs = "";

    private string path;
    private PuzzleLogger logger;
    private float gameStartedAt;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CreateLogFile();
        PuzzleRunRecord.Write(Path.GetDirectoryName(path));
        StartGame();
    }

    private void StartGame()
    {
        // One stand for each hat of the puzzle
        int standCount = FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Exclude).Length;

        gameStartedAt = Time.time;
        logger = new PuzzleLogger(AppendLine, standCount);
        logger.GameStarted(DateTime.Now, Time.time);
    }

    public void RegistrarAgarreSombrero(string nombreSombrero)
    {
        if (string.IsNullOrEmpty(nombreSombrero))
        {
            Debug.LogWarning($"PuzzleLogsManager: Intento de registrar agarre con sombrero vacío.");
            return;
        }

        logger?.HatGrabbed(nombreSombrero, Time.time);
    }

    public void RegistrarSueltaSombrero(string nombreSombrero)
    {
        if (string.IsNullOrEmpty(nombreSombrero))
        {
            Debug.LogWarning($"PuzzleLogsManager: Intento de registrar suelta con sombrero vacío.");
            return;
        }

        logger?.HatReleased(nombreSombrero, Time.time);
    }

    public void RegistrarMostrarPista(string nombreSombrero)
    {
        if (string.IsNullOrEmpty(nombreSombrero))
        {
            Debug.LogWarning($"PuzzleLogsManager: Intento de registrar pista con sombrero vacío.");
            return;
        }

        logger?.ClueShown(nombreSombrero, Time.time);
    }

    public void RegistrarColocacionCorrecta(string nombreSombrero, string nombreStand)
    {
        if (string.IsNullOrEmpty(nombreSombrero) || string.IsNullOrEmpty(nombreStand))
        {
            Debug.LogWarning($"PuzzleLogsManager: Intento de registrar colocación correcta con parámetros vacíos. Sombrero: '{nombreSombrero}', Stand: '{nombreStand}'");
            return;
        }

        logger?.HatPlacedCorrectly(nombreSombrero, nombreStand, Time.time);
    }

    public void RegistrarColocacionIncorrecta(string nombreSombrero, string nombreStand)
    {
        if (string.IsNullOrEmpty(nombreSombrero) || string.IsNullOrEmpty(nombreStand))
        {
            Debug.LogWarning($"PuzzleLogsManager: Intento de registrar colocación incorrecta con parámetros vacíos. Sombrero: '{nombreSombrero}', Stand: '{nombreStand}'");
            return;
        }

        logger?.HatPlacedWrongly(nombreSombrero, nombreStand, Time.time);
    }

    public void RegistrarRemoverSombrero(string nombreSombrero, string nombreStand)
    {
        if (string.IsNullOrEmpty(nombreSombrero) || string.IsNullOrEmpty(nombreStand))
        {
            Debug.LogWarning($"PuzzleLogsManager: Intento de registrar remoción con parámetros vacíos. Sombrero: '{nombreSombrero}', Stand: '{nombreStand}'");
            return;
        }

        logger?.HatRemoved(nombreSombrero, nombreStand, Time.time);
    }

    public void RegistrarCompletarPuzzle()
    {
        logger?.PuzzleCompleted(DateTime.Now, Time.time);
    }

    public void ObtenerEstadisticas(out int totalIntentos, out int totalAciertos, out int totalErrores, out float tiempoTotal)
    {
        totalIntentos = logger != null ? logger.TotalAttempts : 0;
        totalAciertos = logger != null ? logger.CorrectCount : 0;
        totalErrores = logger != null ? logger.ErrorCount : 0;
        tiempoTotal = Time.time - gameStartedAt;
    }

    // The function the logger writes its lines with
    private void AppendLine(string line)
    {
        try
        {
            File.AppendAllText(path, line + "\n");
            Debug.Log($"LOG: {line}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error al escribir en el log: {ex.Message}");
        }
    }

    private void CreateLogFile()
    {
        if (string.IsNullOrEmpty(rutaCustomLogs))
        {
            path = Application.dataPath + "/" + nombreArchivoLogs + "-log.txt";
        }
        else
        {
            // Asegurar que la ruta termine con /
            string rutaLimpia = rutaCustomLogs.Replace("\\", "/");
            if (!rutaLimpia.EndsWith("/"))
                rutaLimpia += "/";

            path = rutaLimpia + nombreArchivoLogs + "-log.txt";

            // Crear directorio si no existe
            string directorio = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }
        }

        Debug.Log("Puzzle log file path: " + path);

        try
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, $"PUZZLE GAME - Log de Actividad\n");
                File.AppendAllText(path, $"Creado el: {DateTime.Now}\n");
                File.AppendAllText(path, $"=========================================\n\n");
                Debug.Log("Puzzle log file creado en: " + path);
            }
            else
            {
                File.AppendAllText(path, $"\n--- NUEVA SESION ---\n");
                File.AppendAllText(path, $"Sesión iniciada el: {DateTime.Now}\n\n");
                Debug.Log("Nueva sesión agregada al log existente");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Error al crear el puzzle log: " + ex.Message);
        }
    }
}

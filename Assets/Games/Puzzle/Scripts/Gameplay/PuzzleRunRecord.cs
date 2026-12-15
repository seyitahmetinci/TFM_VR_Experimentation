using System;
using System.Globalization;
using System.IO;
using UnityEngine;

// One line per Puzzle run: when, who, which version and in which mode (Desktop or VR).
// It is a separate file so that the text of the Puzzle log stays the same.
public static class PuzzleRunRecord
{
    private const string FileName = "puzzle-runs.txt";
    private const string Header = "date and time | participant | version | mode\n";

    public static void Write(string folder)
    {
        string path = Path.Combine(folder, FileName);
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        string line = $"{time} | {RunLogFile.ParticipantId()} | {RunLogFile.Version()} | {RunLogFile.Mode()}\n";

        try
        {
            if (!File.Exists(path)) File.WriteAllText(path, Header);
            File.AppendAllText(path, line);
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not write the Puzzle run record: " + ex.Message);
        }
    }
}

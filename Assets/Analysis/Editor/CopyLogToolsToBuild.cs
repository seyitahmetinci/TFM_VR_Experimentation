using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// After every Windows build, puts the spreadsheet tool into the Logs folder next to the .exe
public class CopyLogToolsToBuild : IPostprocessBuildWithReport
{
    private static readonly string[] Tools = { "summarize_logs.py", "Make spreadsheet.bat" };

    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.StandaloneWindows64) return;

        CopyTo(Path.GetDirectoryName(report.summary.outputPath));
    }

    public static void CopyTo(string buildFolder)
    {
        string logs = Path.Combine(buildFolder, "Logs");
        Directory.CreateDirectory(logs);

        foreach (var tool in Tools)
            File.Copy(Path.Combine(Application.dataPath, "Logs", tool), Path.Combine(logs, tool), true);
    }
}

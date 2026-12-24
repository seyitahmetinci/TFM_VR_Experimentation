using System;
using System.Globalization;
using System.IO;
using UnityEngine;

// One line per Obstacle Course run: when, who, which version and in which mode, and for the
// Walk version in the headset how it was walked.
// It is a separate file so that the text of the course log stays the same.
public static class ObstacleCourseRunRecord
{
    private const string FileName = "ObstacleCourse-runs.txt";
    private const string Header = "date and time | participant | version | mode | walking method (Walk in VR)\n";

    public static void Write()
    {
        string folder = LogFolder.Get(ObstacleCourseLogger.LogSubfolder);
        string path = Path.Combine(folder, FileName);
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        string line = $"{time} | {RunLogFile.ParticipantId()} | {RunLogFile.Version()} | {RunLogFile.Mode()}{WalkingMethodColumn()}\n";

        try
        {
            Directory.CreateDirectory(folder);
            if (!File.Exists(path)) File.WriteAllText(path, Header);
            File.AppendAllText(path, line);
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not write the Obstacle Course run record: " + ex.Message);
        }
    }

    // How the Walk version was walked in the headset, "" for every other case
    public static string WalkingMethodName()
    {
        if (RunLogFile.Version() != "V3_Walk" || RunLogFile.Mode() != "VR") return "";

        return FootInput.Method switch
        {
            WalkMethod.FootTrackers => "foot trackers",
            WalkMethod.ControllersAsFeet => "controllers as feet (test)",
            _ => "arm swing"
        };
    }

    private static string WalkingMethodColumn()
    {
        string method = WalkingMethodName();
        return method.Length == 0 ? "" : " | " + method;
    }
}

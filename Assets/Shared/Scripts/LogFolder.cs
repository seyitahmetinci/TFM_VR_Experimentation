using System.IO;
using UnityEngine;

// Where all the games write their logs:
// in the editor Assets/Logs, in a build a "Logs" folder next to the .exe.
public static class LogFolder
{
    // The scenes have folders typed like "Assets/Logs/1-ShooterSceneLogs"
    private const string EditorPrefix = "Assets/Logs";

    public static string Root
    {
        get
        {
            // In a build, Application.dataPath is the "<game>_Data" folder that sits next to the .exe
            string parent = Application.isEditor
                ? Application.dataPath
                : Directory.GetParent(Application.dataPath).FullName;

            return Path.Combine(parent, "Logs");
        }
    }

    // The real folder for a folder typed in a component. The "Assets/Logs" part stands for the log folder,
    // an empty value means the log folder itself, and a full path (C:\...) is used as it is.
    // The folder is not created here.
    public static string Get(string typed)
    {
        if (string.IsNullOrWhiteSpace(typed)) return Root;

        string folder = typed.Trim().Replace('\\', '/').TrimEnd('/');
        if (Path.IsPathRooted(folder)) return folder;

        if (folder.StartsWith(EditorPrefix)) folder = folder.Substring(EditorPrefix.Length).TrimStart('/');

        return folder.Length == 0 ? Root : Path.Combine(Root, folder);
    }
}

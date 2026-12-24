using System;
using System.IO;

namespace TFM.Shooter
{
    /// <summary>A text log on disk. The caller chooses the folder and the name of the file.</summary>
    public class LogFile
    {
        private readonly Action<string> onError;

        public string FilePath { get; }

        public LogFile(string directory, string fileName, Action<string> onError)
        {
            this.onError = onError;

            try
            {
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

                FilePath = Path.Combine(directory, fileName);
                File.WriteAllText(FilePath, "");
            }
            catch (Exception ex)
            {
                onError?.Invoke("Error creating log file: " + ex);
                FilePath = null;
            }
        }

        public void AppendLine(string line)
        {
            if (string.IsNullOrEmpty(FilePath)) return;

            try
            {
                File.AppendAllText(FilePath, line + "\n");
            }
            catch (Exception ex)
            {
                onError?.Invoke("Error writing log: " + ex);
            }
        }
    }
}

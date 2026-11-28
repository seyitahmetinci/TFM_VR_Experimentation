using System;
using System.IO;

namespace TFM.Shooter
{
    /// <summary>A text log on disk. The caller chooses the folder and passes in the time.</summary>
    public class LogFile
    {
        private const string DefaultBaseName = "reaction-time";

        private readonly Action<string> onError;

        public string FilePath { get; }

        public LogFile(string directory, string baseName, DateTime createdAt, Action<string> onError)
        {
            this.onError = onError;

            try
            {
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

                baseName = string.IsNullOrWhiteSpace(baseName) ? DefaultBaseName : baseName.Trim();

                string fileName = $"{baseName}-{createdAt:yyyyMMdd-HHmmss}.txt";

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

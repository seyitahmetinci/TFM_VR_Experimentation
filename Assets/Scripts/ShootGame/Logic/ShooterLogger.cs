using System;
using Unity.Android.Gradle;

namespace TFM.Shooter
{
    /// <summary>Decides what the Shooter game writes to its logs.</summary>
    public class ShooterLogger
    {
        private readonly Action<string> writeToFile;
        private readonly Action<string> writeToSession;

        private const int MaxLoggedSpawns = 15;
        private int spawnCount;

        public ShooterLogger(Action<string> writeToFile, Action<string> writeToSession)
        {
            this.writeToFile = writeToFile;
            this.writeToSession = writeToSession;
        }

        public void TargetMissed()
        {
            Write("Manual despawn");
            Write("");
        }

        public void TargetHit(float secondsVisible)
        {
            Write($"Reaction time: {secondsVisible:F3} seconds");
            Write("");
        }

        public void TargetSpawned(string targetName)
        {
            if (spawnCount >= MaxLoggedSpawns) return;
            spawnCount++;
            Write($"Spawned object {spawnCount}: {targetName}");
        }

        public void GameEnded(int score, DateTime endTime)
        {
            WriteSessionOnly("");
            WriteSessionOnly("=== Shooter Game Ended ===");
            WriteSessionOnly($"End time: {endTime.ToString("G")}");
            WriteSessionOnly($"Final Score: {score}");
            WriteSessionOnly($"Total Spawns: {spawnCount}");
            WriteSessionOnly("");
        }

        private void Write(string line)
        {
            writeToFile?.Invoke(line);

            if (!string.IsNullOrEmpty(line))
            {
               WriteSessionOnly(line);
            }
        }

        private void WriteSessionOnly(string line)
        {
            writeToSession?.Invoke(line);
        }
    }
}

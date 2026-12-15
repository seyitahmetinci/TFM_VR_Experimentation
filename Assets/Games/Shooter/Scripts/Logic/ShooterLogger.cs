using System;

namespace TFM.Shooter
{
    /// <summary>
    /// Decides what the Shooter game writes to the log file of its run. (What goes into the participant's session
    /// file is the same block for every game, see ParticipantLogBlock.)
    /// </summary>
    public class ShooterLogger
    {
        private readonly Action<string> writeToFile;

        private const int MaxLoggedSpawns = 15;
        private int spawnCount;

        public ShooterLogger(Action<string> writeToFile)
        {
            this.writeToFile = writeToFile;
        }

        public void GameStarted(DateTime startTime)
        {
            writeToFile?.Invoke("Reaction time Log Inmersive");
            writeToFile?.Invoke($"Created: {startTime:G}");
            writeToFile?.Invoke("=====================================");
            writeToFile?.Invoke("");
        }

        public void TargetMissed()
        {
            writeToFile?.Invoke("Manual despawn");
            writeToFile?.Invoke("");
        }

        public void TargetHit(float secondsVisible)
        {
            writeToFile?.Invoke($"Reaction time: {secondsVisible:F3} seconds");
            writeToFile?.Invoke("");
        }

        public void TargetSpawned(string targetName)
        {
            if (spawnCount >= MaxLoggedSpawns) return;
            spawnCount++;
            writeToFile?.Invoke($"Spawned object {spawnCount}: {targetName}");
        }
    }
}

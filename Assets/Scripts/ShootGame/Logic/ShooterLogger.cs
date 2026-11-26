using System;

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

        private void Write(string line)
        {
            writeToFile?.Invoke(line);
            if (!string.IsNullOrEmpty(line))
            {
                writeToSession?.Invoke(line);
            }
        }
    }
}

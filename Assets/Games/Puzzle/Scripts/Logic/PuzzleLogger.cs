using System;

namespace TFM.Puzzle
{
    /// <summary>Decides what the Puzzle game writes to its log. It does not know where the lines go.</summary>
    public class PuzzleLogger
    {
        private readonly Action<string> write;
        private readonly int standCount;

        private float startedAt;

        public PuzzleLogger(Action<string> write, int standCount)
        {
            this.write = write;
            this.standCount = standCount;
        }

        public void GameStarted(DateTime startTime, float now)
        {
            startedAt = now;

            Write("=== INICIO DEL PUZZLE ===");
            Write($"Tiempo de inicio: {startTime}");
            Write($"Objetivo: Colocar {standCount} sombreros en sus stands correctos");
            Write("");
        }

        private void Write(string line)
        {
            write?.Invoke(line);
        }
    }
}

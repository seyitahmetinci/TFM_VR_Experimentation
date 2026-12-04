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

        public void HatGrabbed(string hatName, float now)
        {
            Write($"[{Elapsed(now):F2}s] AGARRE - Sombrero '{hatName}' agarrado");
        }

        public void ClueShown(string hatName, float now)
        {
            Write($"[{Elapsed(now):F2}s] PISTA - Pista mostrada para sombrero '{hatName}'");
        }

        public void HatReleased(string hatName, float now)
        {
            Write($"[{Elapsed(now):F2}s] SUELTA - Sombrero '{hatName}' soltado");
        }

        private float Elapsed(float now)
        {
            return now - startedAt;
        }

        private void Write(string line)
        {
            write?.Invoke(line);
        }
    }
}

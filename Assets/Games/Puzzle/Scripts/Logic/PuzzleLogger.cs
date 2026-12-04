using System;
using System.Collections.Generic;

namespace TFM.Puzzle
{
    /// <summary>Decides what the Puzzle game writes to its log. It does not know where the lines go.</summary>
    public class PuzzleLogger
    {
        // The game reports some events twice in a row, so an event is written once per this many seconds
        private const float RepeatSeconds = 0.5f;

        private readonly Action<string> write;
        private readonly int standCount;

        private readonly Dictionary<string, int> attemptsByHat = new Dictionary<string, int>();
        private readonly Dictionary<string, float> firstGrabByHat = new Dictionary<string, float>();
        private readonly Dictionary<string, float> lastWrittenAt = new Dictionary<string, float>();

        private float startedAt;
        private int correctCount;
        private int errorCount;
        private int totalAttempts;

        public PuzzleLogger(Action<string> write, int standCount)
        {
            this.write = write;
            this.standCount = standCount;
        }

        /// <summary>Hats on their stands now: a removal takes one away.</summary>
        public int CorrectCount => correctCount;

        public int ErrorCount => errorCount;

        /// <summary>Every placement, right or wrong. A removal does not take one away.</summary>
        public int TotalAttempts => totalAttempts;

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
            if (IsRepeat($"AGARRE_{hatName}", now)) return;

            Write($"[{Elapsed(now):F2}s] AGARRE - Sombrero '{hatName}' agarrado");

            // Only the first grab of a hat counts for "time since the first grab"
            if (!firstGrabByHat.ContainsKey(hatName)) firstGrabByHat[hatName] = Elapsed(now);
        }

        public void ClueShown(string hatName, float now)
        {
            if (IsRepeat($"PISTA_{hatName}", now)) return;

            Write($"[{Elapsed(now):F2}s] PISTA - Pista mostrada para sombrero '{hatName}'");
        }

        public void HatReleased(string hatName, float now)
        {
            if (IsRepeat($"SUELTA_{hatName}", now)) return;

            Write($"[{Elapsed(now):F2}s] SUELTA - Sombrero '{hatName}' soltado");
        }

        public void HatPlacedCorrectly(string hatName, string standName, float now)
        {
            if (IsRepeat($"ACIERTO_{hatName}_{standName}", now)) return;

            correctCount++;
            totalAttempts++;
            int attempts = CountAttempt(hatName);
            float elapsed = Elapsed(now);

            Write($"[{elapsed:F2}s] ACIERTO - Sombrero '{hatName}' colocado correctamente en stand '{standName}'");
            Write($"    Progreso: {correctCount}/{standCount} sombreros correctos");
            Write($"    Intentos para este sombrero: {attempts}");

            if (firstGrabByHat.TryGetValue(hatName, out float firstGrab))
                Write($"    Tiempo desde primer agarre: {elapsed - firstGrab:F2}s");

            Write("");
        }

        public void HatPlacedWrongly(string hatName, string standName, float now)
        {
            if (IsRepeat($"ERROR_{hatName}_{standName}", now)) return;

            errorCount++;
            totalAttempts++;
            int attempts = CountAttempt(hatName);

            Write($"[{Elapsed(now):F2}s] ERROR - Sombrero '{hatName}' colocado incorrectamente en stand '{standName}'");
            Write($"    Intentos para este sombrero: {attempts}");
            Write("");
        }

        public void HatRemoved(string hatName, string standName, float now)
        {
            if (IsRepeat($"REMOCION_{hatName}_{standName}", now)) return;

            // A removal undoes a hit, but the count never goes below zero
            correctCount = Math.Max(0, correctCount - 1);

            Write($"[{Elapsed(now):F2}s] REMOCION - Sombrero '{hatName}' removido del stand '{standName}'");
            Write($"    Progreso: {correctCount}/{standCount} sombreros correctos");
            Write("");
        }

        public void PuzzleCompleted(DateTime completedAt, float now)
        {
            float totalSeconds = Elapsed(now);
            float accuracy = correctCount * 100f / totalAttempts;
            float averageSecondsPerHit = totalSeconds / correctCount;

            Write("=== PUZZLE COMPLETADO ===");
            Write("Todos los sombreros colocados correctamente!");
            Write($"Tiempo total: {totalSeconds:F2} segundos ({totalSeconds / 60:F1} minutos)");
            Write("Estadisticas finales:");
            Write($"    - Total de intentos: {totalAttempts}");
            Write($"    - Aciertos: {correctCount}");
            Write($"    - Errores: {errorCount}");
            Write($"    - Precisión: {accuracy:F1}%");
            Write($"    - Promedio de tiempo por acierto: {averageSecondsPerHit:F2}s");
            Write("");
            Write("Detalles por sombrero:");

            foreach (var hat in attemptsByHat)
                Write($"    - {hat.Key}: {hat.Value} intentos");

            Write("");
            Write($"Juego completado el: {completedAt}");
            Write(new string('=', 37));
            Write("");
        }

        // True if this event (the same type, hat and stand) was written less than RepeatSeconds ago.
        // Only an event that is written moves the clock of its key.
        private bool IsRepeat(string eventKey, float now)
        {
            if (lastWrittenAt.TryGetValue(eventKey, out float lastTime) && now - lastTime < RepeatSeconds)
                return true;

            lastWrittenAt[eventKey] = now;
            return false;
        }

        private int CountAttempt(string hatName)
        {
            attemptsByHat.TryGetValue(hatName, out int attempts);
            attempts++;
            attemptsByHat[hatName] = attempts;
            return attempts;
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

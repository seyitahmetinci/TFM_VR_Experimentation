using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    /// <summary>
    /// Plays a whole game through the logger and compares the log with a real run of the Desktop long version
    /// (docs/puzzle-behaviour-contract.md, golden master). The times are chosen to print the same numbers as that run.
    /// </summary>
    public class PuzzleLoggerReplayTests
    {
        [Test]
        public void ReplayOfARealGame_WritesTheSameLogAsTheGame()
        {
            // The real log was written with a decimal point
            var previousCulture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            try
            {
                // Arrange
                var lines = new List<string>();
                var logger = new PuzzleLogger(line => lines.Add(line), standCount: 5);
                var startTime = new DateTime(2026, 12, 4, 12, 21, 59);
                var completedAt = new DateTime(2026, 12, 4, 12, 23, 18);

                // Act: the order of a real round. Every hat is grabbed, shown its clue, let go and placed
                logger.GameStarted(startTime, now: 0f);
                PlaceHat(logger, "MagicianHat", "MagicianHat", at: 19.29f, correct: true);
                PlaceHat(logger, "PoliceCap", "CowboyHat", at: 19.644f, correct: false);
                PlaceHat(logger, "Crown", "Crown", at: 33.83f, correct: true);
                PlaceHat(logger, "VikingHelmet", "VikingHelmet", at: 68.106f, correct: true);
                PlaceHat(logger, "CowboyHat", "CowboyHat", at: 68.106f, correct: true);
                PlaceHat(logger, "PoliceCap", "PoliceCap", at: 68.106f, correct: true);
                logger.PuzzleCompleted(completedAt, now: 68.46f);

                // Assert
                var expected = new[]
                {
                    "=== INICIO DEL PUZZLE ===",
                    $"Tiempo de inicio: {startTime}",
                    "Objetivo: Colocar 5 sombreros en sus stands correctos",
                    "",
                    "[19.29s] AGARRE - Sombrero 'MagicianHat' agarrado",
                    "[19.29s] PISTA - Pista mostrada para sombrero 'MagicianHat'",
                    "[19.29s] SUELTA - Sombrero 'MagicianHat' soltado",
                    "[19.29s] ACIERTO - Sombrero 'MagicianHat' colocado correctamente en stand 'MagicianHat'",
                    "    Progreso: 1/5 sombreros correctos",
                    "    Intentos para este sombrero: 1",
                    "    Tiempo desde primer agarre: 0.00s",
                    "",
                    "[19.64s] AGARRE - Sombrero 'PoliceCap' agarrado",
                    "[19.64s] PISTA - Pista mostrada para sombrero 'PoliceCap'",
                    "[19.64s] SUELTA - Sombrero 'PoliceCap' soltado",
                    "[19.64s] ERROR - Sombrero 'PoliceCap' colocado incorrectamente en stand 'CowboyHat'",
                    "    Intentos para este sombrero: 1",
                    "",
                    "[33.83s] AGARRE - Sombrero 'Crown' agarrado",
                    "[33.83s] PISTA - Pista mostrada para sombrero 'Crown'",
                    "[33.83s] SUELTA - Sombrero 'Crown' soltado",
                    "[33.83s] ACIERTO - Sombrero 'Crown' colocado correctamente en stand 'Crown'",
                    "    Progreso: 2/5 sombreros correctos",
                    "    Intentos para este sombrero: 1",
                    "    Tiempo desde primer agarre: 0.00s",
                    "",
                    "[68.11s] AGARRE - Sombrero 'VikingHelmet' agarrado",
                    "[68.11s] PISTA - Pista mostrada para sombrero 'VikingHelmet'",
                    "[68.11s] SUELTA - Sombrero 'VikingHelmet' soltado",
                    "[68.11s] ACIERTO - Sombrero 'VikingHelmet' colocado correctamente en stand 'VikingHelmet'",
                    "    Progreso: 3/5 sombreros correctos",
                    "    Intentos para este sombrero: 1",
                    "    Tiempo desde primer agarre: 0.00s",
                    "",
                    "[68.11s] AGARRE - Sombrero 'CowboyHat' agarrado",
                    "[68.11s] PISTA - Pista mostrada para sombrero 'CowboyHat'",
                    "[68.11s] SUELTA - Sombrero 'CowboyHat' soltado",
                    "[68.11s] ACIERTO - Sombrero 'CowboyHat' colocado correctamente en stand 'CowboyHat'",
                    "    Progreso: 4/5 sombreros correctos",
                    "    Intentos para este sombrero: 1",
                    "    Tiempo desde primer agarre: 0.00s",
                    "",
                    "[68.11s] AGARRE - Sombrero 'PoliceCap' agarrado",
                    "[68.11s] PISTA - Pista mostrada para sombrero 'PoliceCap'",
                    "[68.11s] SUELTA - Sombrero 'PoliceCap' soltado",
                    "[68.11s] ACIERTO - Sombrero 'PoliceCap' colocado correctamente en stand 'PoliceCap'",
                    "    Progreso: 5/5 sombreros correctos",
                    "    Intentos para este sombrero: 2",
                    "    Tiempo desde primer agarre: 48.46s",
                    "",
                    "=== PUZZLE COMPLETADO ===",
                    "Todos los sombreros colocados correctamente!",
                    "Tiempo total: 68.46 segundos (1.1 minutos)",
                    "Estadisticas finales:",
                    "    - Total de intentos: 6",
                    "    - Aciertos: 5",
                    "    - Errores: 1",
                    "    - Precisión: 83.3%",
                    "    - Promedio de tiempo por acierto: 13.69s",
                    "",
                    "Detalles por sombrero:",
                    "    - MagicianHat: 1 intentos",
                    "    - PoliceCap: 2 intentos",
                    "    - Crown: 1 intentos",
                    "    - VikingHelmet: 1 intentos",
                    "    - CowboyHat: 1 intentos",
                    "",
                    $"Juego completado el: {completedAt}",
                    "=====================================",
                    ""
                };
                CollectionAssert.AreEqual(expected, lines);
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
            }
        }

        private static void PlaceHat(PuzzleLogger logger, string hat, string stand, float at, bool correct)
        {
            logger.HatGrabbed(hat, at);
            logger.ClueShown(hat, at);
            logger.HatReleased(hat, at);

            if (correct) logger.HatPlacedCorrectly(hat, stand, at);
            else logger.HatPlacedWrongly(hat, stand, at);
        }
    }
}

using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class PuzzleLoggerTests
    {
        private const int StandCount = 5;

        private List<string> lines;
        private PuzzleLogger logger;

        [SetUp]
        public void SetUp()
        {
            lines = new List<string>();
            logger = new PuzzleLogger(line => lines.Add(line), StandCount);
        }

        [Test]
        public void GameStarted_WritesTheStartLines()
        {
            // Arrange
            var startTime = new DateTime(2026, 12, 4, 12, 17, 49);

            // Act
            logger.GameStarted(startTime, now: 0f);

            // Assert: the four lines of the contract, in this order
            var expected = new[]
            {
                "=== INICIO DEL PUZZLE ===",
                $"Tiempo de inicio: {startTime}",
                "Objetivo: Colocar 5 sombreros en sus stands correctos",
                ""
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void HatGrabbed_WritesTheLineWithTheSecondsSinceTheStart()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: the hat is grabbed at second 11.5, so 1.5 seconds after the start
            logger.HatGrabbed("MagicianHat", now: 11.5f);

            // Assert: one line, with the elapsed time in two decimals
            var expected = new[]
            {
                $"[{1.5f:F2}s] AGARRE - Sombrero 'MagicianHat' agarrado"
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void ClueShown_WritesTheClueLine()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: the clue of the hat is shown at second 11.5, so 1.5 seconds after the start
            logger.ClueShown("MagicianHat", now: 11.5f);

            // Assert: one line, with the elapsed time in two decimals
            var expected = new[]
            {
                $"[{1.5f:F2}s] PISTA - Pista mostrada para sombrero 'MagicianHat'"
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void HatReleased_WritesTheReleaseLine()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: the hat is let go at second 11.5, so 1.5 seconds after the start
            logger.HatReleased("MagicianHat", now: 11.5f);

            // Assert: one line, with the elapsed time in two decimals
            var expected = new[]
            {
                $"[{1.5f:F2}s] SUELTA - Sombrero 'MagicianHat' soltado"
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void HatPlacedCorrectly_WritesTheHitAndTheProgress()
        {
            // Arrange: the game starts at second 10, the hat is grabbed at second 11
            StartGameAt(second: 10f);
            logger.HatGrabbed("MagicianHat", now: 11f);
            lines.Clear();

            // Act: the hat is placed on its stand at second 13.5, 3.5 seconds after the start
            logger.HatPlacedCorrectly("MagicianHat", "MagicianHat", now: 13.5f);

            // Assert: the hit, the progress, the attempts for this hat, and the time since its first grab (2.5 s)
            var expected = new[]
            {
                $"[{3.5f:F2}s] ACIERTO - Sombrero 'MagicianHat' colocado correctamente en stand 'MagicianHat'",
                "    Progreso: 1/5 sombreros correctos",
                "    Intentos para este sombrero: 1",
                $"    Tiempo desde primer agarre: {2.5f:F2}s",
                ""
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void HatPlacedWrongly_WritesTheErrorAndTheAttempts()
        {
            // Arrange: the game starts at second 10, the hat is grabbed at second 11
            StartGameAt(second: 10f);
            logger.HatGrabbed("PoliceCap", now: 11f);
            lines.Clear();

            // Act: the hat is placed on a wrong stand at second 12, 2 seconds after the start
            logger.HatPlacedWrongly("PoliceCap", "CowboyHat", now: 12f);

            // Assert: the error and the attempts for this hat, without a progress line
            var expected = new[]
            {
                $"[{2f:F2}s] ERROR - Sombrero 'PoliceCap' colocado incorrectamente en stand 'CowboyHat'",
                "    Intentos para este sombrero: 1",
                ""
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void HatRemoved_LowersTheProgressByOne()
        {
            // Arrange: two hats are on their stands
            StartGameAt(second: 10f);
            logger.HatPlacedCorrectly("MagicianHat", "MagicianHat", now: 12f);
            logger.HatPlacedCorrectly("Crown", "Crown", now: 13f);
            lines.Clear();

            // Act: one of them is taken off its stand at second 14.5, 4.5 seconds after the start
            logger.HatRemoved("Crown", "Crown", now: 14.5f);

            // Assert: the removal and the progress without that hat
            var expected = new[]
            {
                $"[{4.5f:F2}s] REMOCION - Sombrero 'Crown' removido del stand 'Crown'",
                "    Progreso: 1/5 sombreros correctos",
                ""
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void HatRemoved_NeverLowersTheProgressBelowZero()
        {
            // Arrange: nothing was placed
            StartGameAt(second: 10f);

            // Act
            logger.HatRemoved("Crown", "Crown", now: 11f);

            // Assert: the progress stays at 0, not -1
            Assert.AreEqual("    Progreso: 0/5 sombreros correctos", lines[1]);
        }

        [Test]
        public void PuzzleCompleted_WritesTheFinalStatistics()
        {
            // Arrange: the game starts at second 10 and has 6 placements: 5 hits and 1 error (the PoliceCap goes wrong once)
            StartGameAt(second: 10f);
            logger.HatPlacedCorrectly("MagicianHat", "MagicianHat", now: 20f);
            logger.HatPlacedWrongly("PoliceCap", "CowboyHat", now: 30f);
            logger.HatPlacedCorrectly("PoliceCap", "PoliceCap", now: 40f);
            logger.HatPlacedCorrectly("Crown", "Crown", now: 50f);
            logger.HatPlacedCorrectly("VikingHelmet", "VikingHelmet", now: 60f);
            logger.HatPlacedCorrectly("CowboyHat", "CowboyHat", now: 65f);
            lines.Clear();
            var completedAt = new DateTime(2026, 12, 4, 12, 23, 18);

            // Act: the puzzle is completed at second 70, so 60 seconds after the start
            logger.PuzzleCompleted(completedAt, now: 70f);

            // Assert: the block of the contract. The precision is 5 hits out of 6 placements, the average time is 60 / 5
            var expected = new[]
            {
                "=== PUZZLE COMPLETADO ===",
                "Todos los sombreros colocados correctamente!",
                $"Tiempo total: {60f:F2} segundos ({1f:F1} minutos)",
                "Estadisticas finales:",
                "    - Total de intentos: 6",
                "    - Aciertos: 5",
                "    - Errores: 1",
                $"    - Precisión: {83.3f:F1}%",
                $"    - Promedio de tiempo por acierto: {12f:F2}s",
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

        [Test]
        public void SameEventOfTheSameHat_WithinHalfASecond_IsIgnored()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: the grab is reported again 0.4 s later (ignored), and once more 0.6 s after the first (written)
            logger.HatGrabbed("Crown", now: 11f);
            logger.HatGrabbed("Crown", now: 11.4f);
            logger.HatGrabbed("Crown", now: 11.6f);

            // Assert: two lines, at 1.00 s and 1.60 s. The ignored one did not move the clock of this event
            var expected = new[]
            {
                $"[{1f:F2}s] AGARRE - Sombrero 'Crown' agarrado",
                $"[{1.6f:F2}s] AGARRE - Sombrero 'Crown' agarrado"
            };
            CollectionAssert.AreEqual(expected, lines);
        }

        [Test]
        public void DifferentEventsOfTheSameHat_AtTheSameTime_AreAllWritten()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: a grab, its clue and its release at the same moment, as the game reports them
            logger.HatGrabbed("Crown", now: 11f);
            logger.ClueShown("Crown", now: 11f);
            logger.HatReleased("Crown", now: 11f);

            // Assert: the event type is part of the key, so none of them is ignored
            Assert.AreEqual(3, lines.Count);
        }

        [Test]
        public void HatPlacedCorrectly_ReportedTwiceWithinHalfASecond_CountsOnce()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: the same hit twice in a row (the stand reports it twice), then a different hat
            logger.HatPlacedCorrectly("Crown", "Crown", now: 12f);
            logger.HatPlacedCorrectly("Crown", "Crown", now: 12.2f);
            logger.HatPlacedCorrectly("MagicianHat", "MagicianHat", now: 12.3f);

            // Assert: the ignored report did not count, so the second hat is the second hit (not the third)
            Assert.AreEqual("    Progreso: 2/5 sombreros correctos", lines[lines.Count - 3]);
            Assert.AreEqual("    Intentos para este sombrero: 1", lines[lines.Count - 2]);
        }

        [Test]
        public void SameHatOnTwoDifferentStands_WithinHalfASecond_IsWrittenTwice()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: the PoliceCap touches two wrong stands almost at once
            logger.HatPlacedWrongly("PoliceCap", "CowboyHat", now: 12f);
            logger.HatPlacedWrongly("PoliceCap", "Crown", now: 12.1f);

            // Assert: the stand is part of the key, so both errors are written, as attempts 1 and 2
            Assert.AreEqual("    Intentos para este sombrero: 1", lines[1]);
            Assert.AreEqual("    Intentos para este sombrero: 2", lines[4]);
        }

        [Test]
        public void Counts_AfterSomePlacements_ExposeTheStatistics()
        {
            // Arrange
            StartGameAt(second: 10f);

            // Act: two hits and one error, and one hit taken away again
            logger.HatPlacedCorrectly("Crown", "Crown", now: 12f);
            logger.HatPlacedCorrectly("MagicianHat", "MagicianHat", now: 13f);
            logger.HatPlacedWrongly("PoliceCap", "CowboyHat", now: 14f);
            logger.HatRemoved("Crown", "Crown", now: 15f);

            // Assert: the hits go down with a removal, the errors and the placements never do
            Assert.AreEqual(1, logger.CorrectCount);
            Assert.AreEqual(1, logger.ErrorCount);
            Assert.AreEqual(3, logger.TotalAttempts);
        }

        // Starts the game at the given second and forgets the start lines, so a test only sees what it causes
        private void StartGameAt(float second)
        {
            logger.GameStarted(new DateTime(2026, 12, 4, 12, 17, 49), second);
            lines.Clear();
        }
    }
}

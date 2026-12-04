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

        // Starts the game at the given second and forgets the start lines, so a test only sees what it causes
        private void StartGameAt(float second)
        {
            logger.GameStarted(new DateTime(2026, 12, 4, 12, 17, 49), second);
            lines.Clear();
        }
    }
}

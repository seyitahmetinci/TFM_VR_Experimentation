using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class PuzzleLoggerTests
    {
        [Test]
        public void GameStarted_WritesTheStartLines()
        {
            // Arrange
            var lines = new List<string>();
            var logger = new PuzzleLogger(line => lines.Add(line), standCount: 5);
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
            // Arrange: the game started at second 10, and the start lines are not what this test is about
            var lines = new List<string>();
            var logger = new PuzzleLogger(line => lines.Add(line), standCount: 5);
            logger.GameStarted(new DateTime(2026, 12, 4, 12, 17, 49), now: 10f);
            lines.Clear();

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
            // Arrange: the game started at second 10, and the start lines are not what this test is about
            var lines = new List<string>();
            var logger = new PuzzleLogger(line => lines.Add(line), standCount: 5);
            logger.GameStarted(new DateTime(2026, 12, 4, 12, 17, 49), now: 10f);
            lines.Clear();

            // Act: the clue of the hat is shown at second 11.5, so 1.5 seconds after the start
            logger.ClueShown("MagicianHat", now: 11.5f);

            // Assert: one line, with the elapsed time in two decimals
            var expected = new[]
            {
                $"[{1.5f:F2}s] PISTA - Pista mostrada para sombrero 'MagicianHat'"
            };
            CollectionAssert.AreEqual(expected, lines);
        }
    }
}

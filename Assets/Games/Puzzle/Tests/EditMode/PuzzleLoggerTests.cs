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
    }
}

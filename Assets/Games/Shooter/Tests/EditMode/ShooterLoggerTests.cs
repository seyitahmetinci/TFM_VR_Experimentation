using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace TFM.Shooter.Tests
{
    public class ShooterLoggerTests
    {
        private static ShooterLogger CreateLogger(List<string> fileLines)
        {
            return new ShooterLogger(writeToFile: line => fileLines.Add(line));
        }

        [Test]
        public void TargetMissed_WritesManualDespawnAndABlankLine()
        {
            // Arrange
            var fileLines = new List<string>();
            var logger = CreateLogger(fileLines);

            // Act
            logger.TargetMissed();

            // Assert
            CollectionAssert.AreEqual(new[] { "Manual despawn", "" }, fileLines);
        }

        [Test]
        public void TargetHit_WritesReactionTimeWithThreeDecimals()
        {
            // Arrange
            var fileLines = new List<string>();
            var logger = CreateLogger(fileLines);

            // Act: tell the logger about a hit after 1.5983 seconds
            logger.TargetHit(1.5983f);

            // Assert: built with the same formatting, so it works with dot or comma decimals
            string expectedLine = "Reaction time: " + 1.5983f.ToString("F3") + " seconds";
            CollectionAssert.AreEqual(new[] { expectedLine, "" }, fileLines);
        }

        [Test]
        public void TargetSpawned_NumbersEachSpawnWithoutBlankLine()
        {
            // Arrange
            var fileLines = new List<string>();
            var logger = CreateLogger(fileLines);

            // Act: two spawns
            logger.TargetSpawned("Red");
            logger.TargetSpawned("Blue");

            // Assert
            CollectionAssert.AreEqual(new[] { "Spawned object 1: Red", "Spawned object 2: Blue" }, fileLines);
        }

        [Test]
        public void TargetSpawned_AfterTheFifteenth_IsNotLogged()
        {
            // Arrange
            var fileLines = new List<string>();
            var logger = CreateLogger(fileLines);

            // Act: announce 16 spawns
            for (int i = 0; i < 16; i++)
            {
                logger.TargetSpawned("Red");
            }

            // Assert
            Assert.AreEqual(15, fileLines.Count);
            Assert.AreEqual("Spawned object 15: Red", fileLines[fileLines.Count - 1]);
        }

        [Test]
        public void GameStarted_WritesTheFileHeader()
        {
            // Arrange
            var fileLines = new List<string>();
            var logger = CreateLogger(fileLines);
            var startTime = new DateTime(2026, 11, 26, 12, 27, 4);

            // Act
            logger.GameStarted(startTime);

            // Assert
            CollectionAssert.AreEqual(new[]
            {
                "Reaction time Log Inmersive",
                $"Created: {startTime:G}",
                "=====================================",
                ""
            }, fileLines);
        }
    }
}

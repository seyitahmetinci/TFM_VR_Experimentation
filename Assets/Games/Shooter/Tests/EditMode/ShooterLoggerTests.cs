using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Shooter.Tests
{
    public class ShooterLoggerTests
    {

        private static ShooterLogger CreateLogger(List<string> fileLines, List<string> sessionLines)
        {
            var logger = new ShooterLogger(
                writeToFile: line => fileLines.Add(line),
                writeToSession: sessionLine => sessionLines.Add(sessionLine));

            return logger;
        }

        [Test]
        public void TargetMissed_WritesManualDespawn_BlankLineOnlyToFile()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);
            
            // Act
            logger.TargetMissed();

            // Assert
            var expected = new List<string>()
            {
                "Manual despawn",
                ""
            };
            CollectionAssert.AreEqual(expected, fileLines);
            CollectionAssert.AreEqual(new[] { "Manual despawn" }, sessionLines);
        }

        [Test]
        public void TargetHit_WritesReactionTimeWithThreeDecimals()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);

            // Act: tell the logger about a hit after 1.5983 seconds
            logger.TargetHit(1.5983f);

            // Assert: what does the file get, and what does the session get?
            // Assert: built with the same formatting, so it works with dot or comma decimals
            string expectedLine = "Reaction time: " + 1.5983f.ToString("F3") + " seconds";
            CollectionAssert.AreEqual(new[] { expectedLine, "" }, fileLines);
            CollectionAssert.AreEqual(new[] { expectedLine }, sessionLines);
        }

        [Test]
        public void ExtraEffectsOn_WritesMarkerToFileAndSession()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);

            // Act
            logger.ExtraEffectsOn();

            // Assert: the marker that separates these logs from experiment data
            CollectionAssert.AreEqual(new[] { "Extra effects: ON" }, fileLines);
            CollectionAssert.AreEqual(new[] { "Extra effects: ON" }, sessionLines);
        }

        [Test]
        public void TargetSpawned_NumbersEachSpawnWithoutBlankLine()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);

            // Act: the two calls from the table
            logger.TargetSpawned("Red");
            logger.TargetSpawned("Blue");

            // Assert: what do the file and the session get?
            CollectionAssert.AreEqual(new[] { "Spawned object 1: Red", "Spawned object 2: Blue" }, fileLines);
            CollectionAssert.AreEqual(new[] { "Spawned object 1: Red", "Spawned object 2: Blue" }, sessionLines);
        }

        [Test]
        public void TargetSpawned_AfterTheFifteenth_IsNotLogged()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);

            // Act: announce 16 spawns
            for (int i = 0; i < 16; i++)
            {
                logger.TargetSpawned("Red");
            }

            // Assert, for BOTH lists:
            Assert.AreEqual(15, fileLines.Count);
            Assert.AreEqual("Spawned object 15: Red", fileLines[fileLines.Count - 1]);
            Assert.AreEqual(15, sessionLines.Count);
            Assert.AreEqual("Spawned object 15: Red", sessionLines[sessionLines.Count - 1]);
        }

        [Test]
        public void GameStarted_WritesASeparateHeaderToEachLog()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);
            var startTime = new DateTime(2026, 11, 26, 12, 27, 4);

            // Act:     start the game with mode "Desktop"
            string gameMode = "Desktop";
            logger.GameStarted(gameMode, startTime);

            // Assert: the file header
            CollectionAssert.AreEqual(new[]
            {
                "Reaction time Log Inmersive",
                $"Created: {startTime:G}",
                "=====================================",
                ""
            }, fileLines);

            var expected = new[]
            {
                  "",
                  "=== Shooter Game - Reaction Time Log ===",
                  $"Mode: {gameMode}",
                  $"Started: {startTime:G}",
                  ""
              };
            CollectionAssert.AreEqual(expected, sessionLines);

        }

        [Test]
        public void GameEnded_WritesSummaryToSessionOnly()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = CreateLogger(fileLines, sessionLines);
            var endTime = new DateTime(2026, 11, 26, 12, 27, 4);

            // Act: two spawns, then end the game with a score of 1
            logger.TargetSpawned("Red");
            logger.TargetSpawned("Blue");
            fileLines.Clear();
            sessionLines.Clear();
            logger.GameEnded(1, endTime);

            // Assert: the six session lines, and nothing in the file
            Assert.AreEqual(0, fileLines.Count);
            var expected = new[]
            {
                  "",
                  "=== Shooter Game Ended ===",
                  $"End time: {endTime.ToString("G")}",
                  $"Final Score: {1}",
                  $"Total Spawns: {2}",
                  ""
              };
            CollectionAssert.AreEqual(expected, sessionLines);

        }

       
    }
}

using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Shooter.Tests
{
    public class ShooterLoggerTests
    {
        [Test]
        public void TargetMissed_WritesManualDespawn_BlankLineOnlyToFile()
        {
            // Arrange
            var fileLines = new List<string>();
            var sessionLines = new List<string>();
            var logger = new ShooterLogger(
                writeToFile: line => fileLines.Add(line),
                writeToSession: sessionLine => sessionLines.Add(sessionLine));

            // Act
            logger.TargetMissed();

            // Assert
            // C: what should fileLines contain, in order?
            // D: what should sessionLines contain?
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
            var logger = new ShooterLogger(
                writeToFile: line => fileLines.Add(line),
                writeToSession: sessionLine => sessionLines.Add(sessionLine));

            // Act: tell the logger about a hit after 1.5983 seconds
            logger.TargetHit(1.5983f);

            // Assert: what does the file get, and what does the session get?
            // Assert: built with the same formatting, so it works with dot or comma decimals
            string expectedLine = "Reaction time: " + 1.5983f.ToString("F3") + " seconds";
            CollectionAssert.AreEqual(new[] { expectedLine, "" }, fileLines);
            CollectionAssert.AreEqual(new[] { expectedLine }, sessionLines);
        }


    }
}

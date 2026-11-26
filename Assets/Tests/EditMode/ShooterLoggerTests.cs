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


    }
}

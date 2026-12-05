using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Puzzle.Tests
{
    public class StandRulesTests
    {
        // A Test behaves as an ordinary method
        [Test]
        public void Place_CorrectHat_ReturnsCorrect()
        {
            //Arrange
            var stand = new StandRules("Crown");

            //Act
            var result = stand.Place("Crown");

            //Assert
            Assert.AreEqual(PlacementResult.Correct, result);
        }
    }
}

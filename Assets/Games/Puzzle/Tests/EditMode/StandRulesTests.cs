using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Puzzle.Tests
{
    public class StandRulesTests
    {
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
        [Test]
        public void Place_CorrectHatAgain_ReturnsIgnored()
        {
            //Arrange
            var stand = new StandRules("Crown");
            //Act
            stand.Place("Crown");
            var result = stand.Place("Crown");
            //Assert
            Assert.AreEqual(PlacementResult.Ignored, result);
        }
        [Test]
        public void Place_OtherHat_ReturnsWrong()
        {
            //Arrange
            var stand = new StandRules("Crown");
            //Act
            var result = stand.Place("PoliceCap");
            //Assert
            Assert.AreEqual(PlacementResult.Wrong, result);
        }
        [Test]
        public void Place_CorrectHatAfterAWrongOne_ReturnsCorrect()
        {
            //Arrange
            var stand = new StandRules("Crown");
            //Act
            stand.Place("PoliceCap");
            var result = stand.Place("Crown");
            //Assert
            Assert.AreEqual(PlacementResult.Correct, result);
        }
    }
}

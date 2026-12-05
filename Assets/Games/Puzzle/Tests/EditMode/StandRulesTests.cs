using NUnit.Framework;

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

        [Test]
        public void Remove_CountedHat_ReturnsTrue()
        {
            //Arrange
            var stand = new StandRules("Crown");
            stand.Place("Crown");
            //Act
            var result = stand.Remove("Crown");
            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void Place_CorrectHatAfterRemoval_ReturnsCorrect()
        {
            //Arrange
            var stand = new StandRules("Crown");
            stand.Place("Crown");
            stand.Remove("Crown");
            //Act
            var result = stand.Place("Crown");
            //Assert
            Assert.AreEqual(PlacementResult.Correct, result);
        }

        [Test]
        public void Remove_OtherHat_ReturnsFalse()
        {
            //Arrange
            var stand = new StandRules("Crown");
            stand.Place("Crown");
            //Act
            var result = stand.Remove("PoliceCap");
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void Remove_OtherHat_KeepsTheStandUsed()
        {
            //Arrange
            var stand = new StandRules("Crown");
            stand.Place("Crown");
            //Act
            stand.Remove("PoliceCap");
            var result = stand.Place("Crown");
            //Assert
            Assert.AreEqual(PlacementResult.Ignored, result);
        }
    }
}

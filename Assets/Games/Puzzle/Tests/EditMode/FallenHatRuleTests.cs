using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class FallenHatRuleTests
    {
        // A hat below 0.5 m is on the floor; it goes back after 2 seconds
        private const float LowestOkHeight = 0.5f;
        private const float SecondsBeforeReturn = 2f;

        private static FallenHatRule NewRule()
        {
            return new FallenHatRule(LowestOkHeight, SecondsBeforeReturn);
        }

        [Test]
        public void ShouldReturn_HatOnTheFloorForLongEnough_ReturnsTrue()
        {
            //Arrange
            var rule = NewRule();
            //Act
            var result = rule.ShouldReturn(0.2f, false, false, 2f);
            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void ShouldReturn_HatOnTheFloorForTooShort_ReturnsFalse()
        {
            //Arrange
            var rule = NewRule();
            //Act
            var result = rule.ShouldReturn(0.2f, false, false, 1.9f);
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldReturn_TimeAddsUpOverSeveralFrames_ReturnsTrueOnTheFrameItReachesTheLimit()
        {
            //Arrange
            var rule = NewRule();
            //Act
            bool first = rule.ShouldReturn(0.2f, false, false, 1f);
            bool second = rule.ShouldReturn(0.2f, false, false, 1f);
            //Assert
            Assert.IsFalse(first);
            Assert.IsTrue(second);
        }

        [Test]
        public void ShouldReturn_HatAboveTheFloor_ReturnsFalseHoweverLong()
        {
            //Arrange
            var rule = NewRule();
            //Act
            var result = rule.ShouldReturn(1.3f, false, false, 100f);
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldReturn_HatHeldByThePlayer_ReturnsFalseHoweverLong()
        {
            //Arrange
            var rule = NewRule();
            //Act
            var result = rule.ShouldReturn(0.2f, true, false, 100f);
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldReturn_HatOnAStand_ReturnsFalseHoweverLong()
        {
            //Arrange
            var rule = NewRule();
            //Act
            var result = rule.ShouldReturn(0.2f, false, true, 100f);
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldReturn_PlayerPicksTheHatUpInTheMiddle_StartsCountingAgain()
        {
            //Arrange
            var rule = NewRule();
            rule.ShouldReturn(0.2f, false, false, 1.5f);
            rule.ShouldReturn(0.2f, true, false, 0.1f);
            //Act
            var result = rule.ShouldReturn(0.2f, false, false, 1.5f);
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldReturn_HatLiftedOffTheFloorInTheMiddle_StartsCountingAgain()
        {
            //Arrange
            var rule = NewRule();
            rule.ShouldReturn(0.2f, false, false, 1.5f);
            rule.ShouldReturn(1.0f, false, false, 0.1f);
            //Act
            var result = rule.ShouldReturn(0.2f, false, false, 1.5f);
            //Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldReturn_AfterTheHatWasSentBack_StartsCountingAgain()
        {
            //Arrange
            var rule = NewRule();
            rule.ShouldReturn(0.2f, false, false, 2f);
            //Act
            var result = rule.ShouldReturn(0.2f, false, false, 1f);
            //Assert
            Assert.IsFalse(result);
        }
    }
}

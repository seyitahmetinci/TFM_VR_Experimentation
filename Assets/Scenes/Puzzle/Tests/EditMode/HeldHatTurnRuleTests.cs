using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class HeldHatTurnRuleTests
    {
        [Test]
        public void TurnDirection_FirmPushToTheRight_ReturnsRight()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(1f, 0f);
            //Assert
            Assert.AreEqual(1, result);
        }

        [Test]
        public void TurnDirection_FirmPushToTheLeft_ReturnsLeft()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(-1f, 0f);
            //Assert
            Assert.AreEqual(-1, result);
        }

        [Test]
        public void TurnDirection_PushUp_ReturnsNone()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(0f, 1f);
            //Assert
            Assert.AreEqual(0, result);
        }

        [Test]
        public void TurnDirection_PullDown_ReturnsNoneInsteadOfTurningAround()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(0f, -1f);
            //Assert
            Assert.AreEqual(0, result);
        }

        [Test]
        public void TurnDirection_PushUpWithSidewaysDrift_ReturnsNone()
        {
            //Act (about 40 degrees off straight up, which the normal snap turn would count as a turn)
            int result = HeldHatTurnRule.TurnDirection(0.65f, 0.76f);
            //Assert
            Assert.AreEqual(0, result);
        }

        [Test]
        public void TurnDirection_DiagonalPush_ReturnsNone()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(0.7f, 0.7f);
            //Assert
            Assert.AreEqual(0, result);
        }

        [Test]
        public void TurnDirection_AlmostSidewaysPush_ReturnsRight()
        {
            //Act (about 10 degrees above sideways)
            int result = HeldHatTurnRule.TurnDirection(0.98f, 0.17f);
            //Assert
            Assert.AreEqual(1, result);
        }

        [Test]
        public void TurnDirection_SidewaysButTooLight_ReturnsNone()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(0.4f, 0f);
            //Assert
            Assert.AreEqual(0, result);
        }

        [Test]
        public void TurnDirection_NoPush_ReturnsNone()
        {
            //Act
            int result = HeldHatTurnRule.TurnDirection(0f, 0f);
            //Assert
            Assert.AreEqual(0, result);
        }
    }
}

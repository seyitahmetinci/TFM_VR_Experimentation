using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class CheckPressRuleTests
    {
        private const float Cooldown = 0.5f;

        [Test]
        public void TryPress_FirstPressWellAfterStart_IsAccepted()
        {
            //Arrange
            var rule = new CheckPressRule();
            //Act
            bool accepted = rule.TryPress(10f, Cooldown, false);
            //Assert
            Assert.IsTrue(accepted);
        }

        // The cooldown clock starts at 0, so a press in the first half second of the scene is refused.
        // This is how the button always behaved; the test keeps it from changing by accident.
        [Test]
        public void TryPress_InTheFirstCooldownOfTheScene_IsRefused()
        {
            //Arrange
            var rule = new CheckPressRule();
            //Act
            bool accepted = rule.TryPress(0.3f, Cooldown, false);
            //Assert
            Assert.IsFalse(accepted);
        }

        [Test]
        public void TryPress_AgainDuringTheCooldown_IsRefused()
        {
            //Arrange
            var rule = new CheckPressRule();
            rule.TryPress(10f, Cooldown, false);
            //Act
            bool accepted = rule.TryPress(10.2f, Cooldown, false);
            //Assert
            Assert.IsFalse(accepted);
        }

        [Test]
        public void TryPress_ExactlyWhenTheCooldownEnds_IsAccepted()
        {
            //Arrange
            var rule = new CheckPressRule();
            rule.TryPress(10f, Cooldown, false);
            //Act
            bool accepted = rule.TryPress(10.5f, Cooldown, false);
            //Assert
            Assert.IsTrue(accepted);
        }

        [Test]
        public void TryPress_RefusedPressDoesNotRestartTheCooldown()
        {
            //Arrange
            var rule = new CheckPressRule();
            rule.TryPress(10f, Cooldown, false);
            rule.TryPress(10.4f, Cooldown, false); // refused
            //Act
            bool accepted = rule.TryPress(10.5f, Cooldown, false);
            //Assert
            Assert.IsTrue(accepted);
        }

        [Test]
        public void TryPress_WhileBusy_IsRefusedEvenAfterTheCooldown()
        {
            //Arrange
            var rule = new CheckPressRule();
            //Act
            bool accepted = rule.TryPress(10f, Cooldown, true);
            //Assert
            Assert.IsFalse(accepted);
        }

        [Test]
        public void TryPress_BusyPressDoesNotStartTheCooldown()
        {
            //Arrange
            var rule = new CheckPressRule();
            rule.TryPress(10f, Cooldown, true); // refused because busy
            //Act
            bool accepted = rule.TryPress(10.1f, Cooldown, false);
            //Assert
            Assert.IsTrue(accepted);
        }

        [Test]
        public void IsPresser_PlayerTag_ReturnsTrue()
        {
            Assert.IsTrue(CheckPressRule.IsPresser(true, "Anything"));
        }

        [TestCase("Left Hand")]
        [TestCase("RightHand Controller")]
        [TestCase("Right Controller")]
        public void IsPresser_HandOrControllerName_ReturnsTrue(string name)
        {
            Assert.IsTrue(CheckPressRule.IsPresser(false, name));
        }

        [TestCase("Crown")]
        [TestCase("Hat")]
        [TestCase("")]
        public void IsPresser_OtherThings_ReturnsFalse(string name)
        {
            Assert.IsFalse(CheckPressRule.IsPresser(false, name));
        }
    }
}

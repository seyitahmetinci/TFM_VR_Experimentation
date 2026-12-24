using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class EyeShotRuleTests
    {
        private const float Cooldown = 1f;

        [Test]
        public void TryShoot_LookingAtTargetForTheFirstTime_Shoots()
        {
            // Arrange
            var rule = new EyeShotRule(Cooldown);

            // Act: the player looks at a target right at the start
            bool shot = rule.TryShoot(now: 0.2f, lookingAtTarget: true);

            // Assert
            Assert.IsTrue(shot);
        }

        [Test]
        public void TryShoot_NotLookingAtTarget_DoesNotShoot()
        {
            // Arrange
            var rule = new EyeShotRule(Cooldown);

            // Act
            bool shot = rule.TryShoot(now: 5f, lookingAtTarget: false);

            // Assert
            Assert.IsFalse(shot);
        }

        [Test]
        public void TryShoot_LookingAwayDoesNotStartTheCooldown()
        {
            // Arrange
            var rule = new EyeShotRule(Cooldown);

            // Act: look away at 2.0 s, then at a target 0.1 s later
            rule.TryShoot(now: 2f, lookingAtTarget: false);
            bool shot = rule.TryShoot(now: 2.1f, lookingAtTarget: true);

            // Assert: no shot was fired before, so nothing to wait for
            Assert.IsTrue(shot);
        }

        [Test]
        public void TryShoot_StillLookingAtTargetDuringCooldown_DoesNotShootAgain()
        {
            // Arrange
            var rule = new EyeShotRule(Cooldown);
            rule.TryShoot(now: 3f, lookingAtTarget: true);

            // Act: 0.5 s later the player is still looking at a target
            bool shot = rule.TryShoot(now: 3.5f, lookingAtTarget: true);

            // Assert
            Assert.IsFalse(shot);
        }

        [Test]
        public void TryShoot_WhenTheCooldownHasPassed_ShootsAgain()
        {
            // Arrange
            var rule = new EyeShotRule(Cooldown);
            rule.TryShoot(now: 3f, lookingAtTarget: true);

            // Act: exactly one cooldown later
            bool shot = rule.TryShoot(now: 4f, lookingAtTarget: true);

            // Assert
            Assert.IsTrue(shot);
        }

        [Test]
        public void TryShoot_ARefusedShotDoesNotRestartTheCooldown()
        {
            // Arrange: shot at 3.0 s, refused at 3.9 s
            var rule = new EyeShotRule(Cooldown);
            rule.TryShoot(now: 3f, lookingAtTarget: true);
            rule.TryShoot(now: 3.9f, lookingAtTarget: true);

            // Act: 4.0 s is one cooldown after the shot, not after the refusal
            bool shot = rule.TryShoot(now: 4f, lookingAtTarget: true);

            // Assert
            Assert.IsTrue(shot);
        }
    }
}

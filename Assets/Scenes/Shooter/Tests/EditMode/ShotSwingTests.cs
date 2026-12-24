using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class ShotSwingTests
    {
        // Like the hammer: waits pulled back (-35), falls forward to 0
        private const float Rest = -35f;
        private const float Shot = 0f;
        private const float ToShot = 0.04f;
        private const float Hold = 0.05f;
        private const float Back = 0.16f;

        private static ShotSwing NewHammer() => new ShotSwing(Rest, Shot, ToShot, Hold, Back);

        [Test]
        public void NewSwing_WaitsInTheRestPose()
        {
            var swing = NewHammer();

            Assert.AreEqual(Rest, swing.Angle, 0.0001f);
            Assert.IsFalse(swing.IsMoving);
        }

        [Test]
        public void Advance_WithoutAShot_StaysAtRest()
        {
            var swing = NewHammer();

            swing.Advance(1f);

            Assert.AreEqual(Rest, swing.Angle, 0.0001f);
        }

        [Test]
        public void Shot_HalfwayToTheShotPose_IsBetweenRestAndShot()
        {
            var swing = NewHammer();

            swing.Shot();
            swing.Advance(ToShot / 2f);

            Assert.IsTrue(swing.IsMoving);
            Assert.Greater(swing.Angle, Rest);
            Assert.Less(swing.Angle, Shot);
        }

        [Test]
        public void Shot_WhenTheWayToTheShotPoseIsOver_IsInTheShotPose()
        {
            var swing = NewHammer();

            swing.Shot();
            swing.Advance(ToShot);

            Assert.AreEqual(Shot, swing.Angle, 0.0001f);
        }

        [Test]
        public void Shot_StaysInTheShotPoseForAMoment()
        {
            var swing = NewHammer();

            swing.Shot();
            swing.Advance(ToShot + Hold / 2f);

            Assert.AreEqual(Shot, swing.Angle, 0.0001f);
            Assert.IsTrue(swing.IsMoving);
        }

        [Test]
        public void Shot_AfterTheWholeMovement_IsBackAtRest()
        {
            var swing = NewHammer();

            swing.Shot();
            swing.Advance(ToShot + Hold + Back);

            Assert.AreEqual(Rest, swing.Angle, 0.0001f);
            Assert.IsFalse(swing.IsMoving);
        }

        [Test]
        public void Advance_WithAHugeStep_FinishesTheWholeMovement()
        {
            var swing = NewHammer();

            swing.Shot();
            swing.Advance(100f);

            Assert.AreEqual(Rest, swing.Angle, 0.0001f);
            Assert.IsFalse(swing.IsMoving);
        }

        [Test]
        public void Shot_WhileGoingBack_StartsFromWhereItIsWithoutJumping()
        {
            var swing = NewHammer();
            swing.Shot();
            swing.Advance(ToShot + Hold + Back / 2f);
            float angleBeforeTheSecondShot = swing.Angle;

            swing.Shot();

            Assert.AreEqual(angleBeforeTheSecondShot, swing.Angle, 0.0001f);

            swing.Advance(ToShot);
            Assert.AreEqual(Shot, swing.Angle, 0.0001f);

            swing.Advance(Hold + Back);
            Assert.AreEqual(Rest, swing.Angle, 0.0001f);
        }

        [Test]
        public void Swing_CanMoveTheOtherWay_LikeATriggerThatIsPulledAndReleased()
        {
            // Like the trigger: rests at 0 and is pulled to 15
            var trigger = new ShotSwing(0f, 15f, 0.03f, 0.04f, 0.12f);

            trigger.Shot();
            trigger.Advance(0.03f);
            Assert.AreEqual(15f, trigger.Angle, 0.0001f);

            trigger.Advance(0.04f + 0.12f);
            Assert.AreEqual(0f, trigger.Angle, 0.0001f);
        }

        [Test]
        public void Constructor_WithoutADuration_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new ShotSwing(Rest, Shot, 0f, Hold, Back));
        }
    }
}

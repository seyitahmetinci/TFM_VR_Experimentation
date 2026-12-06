using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class HammerSwingTests
    {
        private const float Cocked = -35f;
        private const float Fall = 0.04f;
        private const float Hold = 0.05f;
        private const float Cock = 0.16f;

        private static HammerSwing NewHammer() => new HammerSwing(Cocked, Fall, Hold, Cock);

        [Test]
        public void NewHammer_WaitsCocked()
        {
            var hammer = NewHammer();

            Assert.AreEqual(Cocked, hammer.Angle, 0.0001f);
            Assert.IsFalse(hammer.IsMoving);
        }

        [Test]
        public void Advance_WithoutAShot_StaysCocked()
        {
            var hammer = NewHammer();

            hammer.Advance(1f);

            Assert.AreEqual(Cocked, hammer.Angle, 0.0001f);
        }

        [Test]
        public void Shot_HalfwayThroughTheFall_IsBetweenCockedAndForward()
        {
            var hammer = NewHammer();

            hammer.Shot();
            hammer.Advance(Fall / 2f);

            Assert.IsTrue(hammer.IsMoving);
            Assert.Greater(hammer.Angle, Cocked);
            Assert.Less(hammer.Angle, 0f);
        }

        [Test]
        public void Shot_WhenTheFallIsOver_TheHammerIsForward()
        {
            var hammer = NewHammer();

            hammer.Shot();
            hammer.Advance(Fall);

            Assert.AreEqual(0f, hammer.Angle, 0.0001f);
        }

        [Test]
        public void Shot_StaysForwardForAMoment()
        {
            var hammer = NewHammer();

            hammer.Shot();
            hammer.Advance(Fall + Hold / 2f);

            Assert.AreEqual(0f, hammer.Angle, 0.0001f);
            Assert.IsTrue(hammer.IsMoving);
        }

        [Test]
        public void Shot_AfterTheWholeMovement_TheHammerIsCockedAgain()
        {
            var hammer = NewHammer();

            hammer.Shot();
            hammer.Advance(Fall + Hold + Cock);

            Assert.AreEqual(Cocked, hammer.Angle, 0.0001f);
            Assert.IsFalse(hammer.IsMoving);
        }

        [Test]
        public void Advance_WithAHugeStep_FinishesTheWholeMovement()
        {
            var hammer = NewHammer();

            hammer.Shot();
            hammer.Advance(100f);

            Assert.AreEqual(Cocked, hammer.Angle, 0.0001f);
            Assert.IsFalse(hammer.IsMoving);
        }

        [Test]
        public void Shot_WhileBeingPulledBack_FallsFromWhereItIsWithoutJumping()
        {
            var hammer = NewHammer();
            hammer.Shot();
            hammer.Advance(Fall + Hold + Cock / 2f);
            float angleBeforeTheSecondShot = hammer.Angle;

            hammer.Shot();

            Assert.AreEqual(angleBeforeTheSecondShot, hammer.Angle, 0.0001f);

            hammer.Advance(Fall);
            Assert.AreEqual(0f, hammer.Angle, 0.0001f);

            hammer.Advance(Hold + Cock);
            Assert.AreEqual(Cocked, hammer.Angle, 0.0001f);
        }

        [Test]
        public void Constructor_WithoutADuration_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new HammerSwing(Cocked, 0f, Hold, Cock));
        }
    }
}

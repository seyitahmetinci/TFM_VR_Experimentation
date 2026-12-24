using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class CylinderTurnTests
    {
        private const int Chambers = 7;
        private const float SettleSpeed = 20f;
        private const float OneChamber = -360f / Chambers;

        // Long enough for the turn to finish, in frames of about 60 per second
        private static void LetItSettle(CylinderTurn turn)
        {
            for (int frame = 0; frame < 120; frame++) turn.Advance(1f / 60f);
        }

        [Test]
        public void NewCylinder_IsAtRestAtZero()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            Assert.AreEqual(0f, turn.Angle, 0.0001f);
            Assert.IsFalse(turn.IsTurning);
        }

        [Test]
        public void Advance_WithoutAShot_StaysStill()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            LetItSettle(turn);

            Assert.AreEqual(0f, turn.Angle, 0.0001f);
        }

        [Test]
        public void Shot_TurnsOneChamberClockwiseOnceItHasSettled()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            turn.Shot();
            LetItSettle(turn);

            Assert.AreEqual(OneChamber, turn.Angle, 0.0001f);
            Assert.IsFalse(turn.IsTurning);
        }

        [Test]
        public void Shot_RightAfterwards_HasOnlyStartedToTurn()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            turn.Shot();
            turn.Advance(1f / 60f);

            Assert.IsTrue(turn.IsTurning);
            Assert.Less(turn.Angle, 0f);
            Assert.Greater(turn.Angle, OneChamber);
        }

        [Test]
        public void Advance_NeverGoesPastTheTarget_EvenWithAHugeStep()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            turn.Shot();
            turn.Advance(100f);

            Assert.GreaterOrEqual(turn.Angle, OneChamber);
        }

        [Test]
        public void Shots_BeforeItHasSettled_AddUp()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            turn.Shot();
            turn.Advance(1f / 60f);
            turn.Shot();
            LetItSettle(turn);

            Assert.AreEqual(2 * OneChamber, turn.Angle, 0.0001f);
        }

        [Test]
        public void SevenShots_MakeAFullTurn()
        {
            var turn = new CylinderTurn(Chambers, SettleSpeed);

            for (int shot = 0; shot < Chambers; shot++) turn.Shot();
            LetItSettle(turn);

            Assert.AreEqual(-360f, turn.Angle, 0.001f);
        }

        [Test]
        public void Constructor_WithoutChambers_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new CylinderTurn(0, SettleSpeed));
        }
    }
}

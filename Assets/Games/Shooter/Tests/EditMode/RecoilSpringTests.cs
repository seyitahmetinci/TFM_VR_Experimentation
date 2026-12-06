using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class RecoilSpringTests
    {
        private const float Frequency = 9f;
        private const float Damping = 0.18f;
        private const float Peak = 0.05f;

        private static RecoilSpring NewSpring() => new RecoilSpring(Frequency, Damping, Peak);

        // Steps of 1 ms for the given time, and returns the biggest and smallest offset seen on the way
        private static void Run(RecoilSpring spring, float seconds, out float biggest, out float smallest)
        {
            biggest = spring.Offset;
            smallest = spring.Offset;
            for (float t = 0f; t < seconds; t += 0.001f)
            {
                spring.Advance(0.001f);
                if (spring.Offset > biggest) biggest = spring.Offset;
                if (spring.Offset < smallest) smallest = spring.Offset;
            }
        }

        [Test]
        public void NewSpring_IsAtRest()
        {
            var spring = NewSpring();

            Assert.AreEqual(0f, spring.Offset);
            Assert.IsFalse(spring.IsMoving);
        }

        [Test]
        public void Advance_WithoutAShot_StaysAtRest()
        {
            var spring = NewSpring();

            spring.Advance(1f);

            Assert.AreEqual(0f, spring.Offset);
            Assert.IsFalse(spring.IsMoving);
        }

        [Test]
        public void Shot_PushesBackFirst()
        {
            var spring = NewSpring();

            spring.Shot();
            spring.Advance(0.01f);

            Assert.IsTrue(spring.IsMoving);
            Assert.Greater(spring.Offset, 0f);
        }

        [Test]
        public void Shot_TheFirstPushReachesTheWantedPeak()
        {
            var spring = NewSpring();

            spring.Shot();
            Run(spring, 0.5f, out float biggest, out _);

            Assert.AreEqual(Peak, biggest, Peak * 0.03f);
        }

        [Test]
        public void Shot_SpringsForwardPastRestAndWobbles()
        {
            var spring = NewSpring();

            spring.Shot();
            Run(spring, 0.5f, out _, out float smallest);

            Assert.Less(smallest, 0f);
            Assert.Greater(smallest, -Peak); // the rebound is smaller than the push
        }

        [Test]
        public void Shot_SettlesToExactlyRest()
        {
            var spring = NewSpring();

            spring.Shot();
            Run(spring, 2f, out _, out _);

            Assert.AreEqual(0f, spring.Offset);
            Assert.IsFalse(spring.IsMoving);
        }

        [Test]
        public void Advance_OneLongStep_GivesTheSameAsManyShortOnes()
        {
            var longStep = NewSpring();
            var shortSteps = NewSpring();

            longStep.Shot();
            shortSteps.Shot();
            longStep.Advance(0.1f);
            for (int i = 0; i < 100; i++) shortSteps.Advance(0.001f);

            Assert.AreEqual(shortSteps.Offset, longStep.Offset, 0.0001f);
        }

        [Test]
        public void Shots_BeforeItHasSettled_DoNotPileUp()
        {
            var spring = NewSpring();

            for (int shot = 0; shot < 10; shot++) spring.Shot();
            Run(spring, 0.5f, out float biggest, out _);

            Assert.AreEqual(Peak, biggest, Peak * 0.03f);
        }

        [Test]
        public void Shot_WhileStillShaking_NeverGoesFarBeyondTwicePeak()
        {
            var spring = NewSpring();
            float biggest = 0f;

            for (int shot = 0; shot < 6; shot++)
            {
                spring.Shot();
                for (int i = 0; i < 40; i++)
                {
                    spring.Advance(0.001f);
                    if (spring.Offset > biggest) biggest = spring.Offset;
                }
            }

            Assert.LessOrEqual(biggest, Peak * 2f);
        }

        // Full damping: goes back and returns, never passing where it started

        private static RecoilSpring NewFullyDamped() => new RecoilSpring(3.2f, 1f, Peak);

        [Test]
        public void FullyDamped_PushesBackToTheWantedPeakInAboutATwentiethOfASecond()
        {
            var spring = NewFullyDamped();
            float biggest = 0f;
            float timeOfBiggest = 0f;

            spring.Shot();
            for (float t = 0f; t < 0.6f; t += 0.001f)
            {
                spring.Advance(0.001f);
                if (spring.Offset > biggest) { biggest = spring.Offset; timeOfBiggest = t; }
            }

            Assert.AreEqual(Peak, biggest, Peak * 0.03f);
            Assert.AreEqual(0.05f, timeOfBiggest, 0.01f);
        }

        [Test]
        public void FullyDamped_NeverGoesForwardPastWhereItStarted()
        {
            var spring = NewFullyDamped();

            spring.Shot();
            Run(spring, 1f, out _, out float smallest);

            Assert.GreaterOrEqual(smallest, 0f);
        }

        [Test]
        public void FullyDamped_ReturnsToExactlyRestInAboutAHalfSecond()
        {
            var spring = NewFullyDamped();

            spring.Shot();
            Run(spring, 0.6f, out _, out _);

            Assert.AreEqual(0f, spring.Offset);
            Assert.IsFalse(spring.IsMoving);
        }

        [Test]
        public void FullyDamped_ShotsWhileMoving_StillNeverGoForward()
        {
            var spring = NewFullyDamped();
            float smallest = 0f;

            for (int shot = 0; shot < 8; shot++)
            {
                spring.Shot();
                for (int i = 0; i < 60; i++)
                {
                    spring.Advance(0.001f);
                    if (spring.Offset < smallest) smallest = spring.Offset;
                }
            }

            Assert.GreaterOrEqual(smallest, 0f);
        }

        [Test]
        public void FullyDamped_OneLongStep_GivesTheSameAsManyShortOnes()
        {
            var longStep = NewFullyDamped();
            var shortSteps = NewFullyDamped();

            longStep.Shot();
            shortSteps.Shot();
            longStep.Advance(0.1f);
            for (int i = 0; i < 100; i++) shortSteps.Advance(0.001f);

            Assert.AreEqual(shortSteps.Offset, longStep.Offset, 0.0001f);
        }

        [Test]
        public void Constructor_WithBadValues_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new RecoilSpring(0f, Damping, Peak));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new RecoilSpring(Frequency, 0f, Peak));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new RecoilSpring(Frequency, 1.01f, Peak));
        }
    }
}

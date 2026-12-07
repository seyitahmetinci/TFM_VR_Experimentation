using System;
using NUnit.Framework;

namespace TFM.ObstacleCourse.Tests
{
    // Marching is simulated frame by frame, with the heights two foot trackers would report
    public class MarchDetectorTests
    {
        private const float Frame = 1f / 90f;

        private MarchDetector detector;
        private float time;
        private float leftRest;
        private float rightRest;

        [SetUp]
        public void SetUp()
        {
            detector = new MarchDetector();
            time = 0f;
            leftRest = rightRest = 0.1f;
            Stand(1f);
        }

        [Test]
        public void StandingStillTakesNoStep()
        {
            Assert.AreEqual(0, Stand(10f));
        }

        [Test]
        public void EveryLiftAfterTheFirstIsAStep()
        {
            Assert.AreEqual(9, March(10));
        }

        [Test]
        public void LiftingTheSameFootAgainAndAgainDoesNotMove()
        {
            int steps = 0;
            for (int i = 0; i < 6; i++) steps += Lift(0.15f, 0f);

            Assert.AreEqual(0, steps);
        }

        [Test]
        public void ShufflingTheFeetDoesNotMove()
        {
            Assert.AreEqual(0, March(10, 0.04f));
        }

        [Test]
        public void JumpingWithBothFeetDoesNotMove()
        {
            int steps = 0;
            for (int i = 0; i < 6; i++) steps += Lift(0.2f, 0.2f);

            Assert.AreEqual(0, steps);
        }

        [Test]
        public void AfterAPauseTheFirstLiftOnlyStartsTheWalkAgain()
        {
            March(3); // left, right, left
            Stand(3f);

            Assert.AreEqual(0, Lift(0f, 0.15f));
            Assert.AreEqual(1, Lift(0.15f, 0f));
        }

        [Test]
        public void WorksWhereverTheTrackersAreStrapped()
        {
            leftRest = 0.45f;  // up the shin
            rightRest = 0.08f; // on the foot
            Stand(5f);

            Assert.AreEqual(9, March(10));
        }

        [Test]
        public void ForgetsABadReadingAfterAFewSeconds()
        {
            detector.Update(time += Frame, -2f, -2f); // the tracking jumped for one frame
            Stand(5f);

            Assert.AreEqual(9, March(10));
        }

        [Test]
        public void CountsQuickMarchingWhereOneFootLiftsBeforeTheOtherIsDown()
        {
            int steps = 0;
            // Each foot starts to rise while the other is still on the way down
            for (float t = 0f; t < 3f; t += Frame)
            {
                float phase = (float)Math.Sin(t * Math.PI / 0.35f);
                float left = Math.Max(0f, phase + 0.2f) * 0.13f;
                float right = Math.Max(0f, -phase + 0.2f) * 0.13f;
                if (detector.Update(time += Frame, leftRest + left, rightRest + right)) steps++;
            }

            Assert.GreaterOrEqual(steps, 6);
        }

        private int Stand(float seconds)
        {
            int steps = 0;
            for (float t = 0f; t < seconds; t += Frame)
                if (detector.Update(time += Frame, leftRest, rightRest)) steps++;
            return steps;
        }

        // Left, right, left, right ...
        private int March(int lifts, float height = 0.15f)
        {
            int steps = 0;
            for (int i = 0; i < lifts; i++)
                steps += i % 2 == 0 ? Lift(height, 0f) : Lift(0f, height);
            return steps;
        }

        // Raises and lowers the feet over 0.4 seconds, then stands for a moment
        private int Lift(float leftHeight, float rightHeight)
        {
            const float duration = 0.4f;
            int steps = 0;
            for (float t = 0f; t < duration; t += Frame)
            {
                float part = (float)Math.Sin(t / duration * Math.PI);
                if (detector.Update(time += Frame, leftRest + leftHeight * part, rightRest + rightHeight * part))
                    steps++;
            }
            return steps + Stand(0.1f);
        }
    }
}

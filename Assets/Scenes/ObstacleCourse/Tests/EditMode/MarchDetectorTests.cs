using System;
using NUnit.Framework;

namespace TFM.ObstacleCourse.Tests
{
    // Marching is simulated frame by frame, with the heights two foot trackers would report
    public class MarchDetectorTests
    {
        private const float Frame = 1f / 90f;
        private const float OnTheFloor = 0.08f; // a tracker strapped to a foot that is standing
        private const float Lifted = 0.3f;

        private MarchDetector detector;
        private float time;

        [SetUp]
        public void SetUp()
        {
            detector = new MarchDetector();
            time = 0f;
        }

        [Test]
        public void TheOtherFootAfterTheFirstIsAStep()
        {
            Assert.AreEqual(0, Lift(Lifted, OnTheFloor));
            Assert.AreEqual(1, Lift(OnTheFloor, Lifted));
        }

        [Test]
        public void LiftingTheSameFootAgainDoesNotMove()
        {
            int steps = 0;
            for (int i = 0; i < 6; i++) steps += Lift(Lifted, OnTheFloor);

            Assert.AreEqual(0, steps);
        }

        [Test]
        public void AFootBelowTwentyCentimetresIsNotRaised()
        {
            int steps = 0;
            for (int i = 0; i < 6; i++) steps += i % 2 == 0 ? Lift(0.19f, OnTheFloor) : Lift(OnTheFloor, 0.19f);

            Assert.AreEqual(0, steps);
        }

        // As in the original: at a brisk march a step is still going on when the next foot comes down,
        // so only every second lift moves the player
        [TestCase(0.35f, 10)]
        [TestCase(0.5f, 10)]
        [TestCase(0.7f, 19)]
        [TestCase(1f, 19)]
        public void StepsInTwentyLiftsDependOnThePaceAsTheyDidOriginally(float secondsPerLift, int expected)
        {
            int steps = 0;
            for (int lift = 0; lift < 20; lift++)
            {
                float height = Lifted - OnTheFloor;
                steps += lift % 2 == 0
                    ? Lift(OnTheFloor + height, OnTheFloor, secondsPerLift)
                    : Lift(OnTheFloor, OnTheFloor + height, secondsPerLift);
            }

            Assert.AreEqual(expected, steps);
        }

        [Test]
        public void DecidesLikeTheOriginalForAnyFootMovement()
        {
            var random = new Random(1);
            var original = new OriginalRule();
            float left = OnTheFloor, right = OnTheFloor;

            for (int frame = 0; frame < 200000; frame++)
            {
                if (random.Next(20) == 0) left = (float)random.NextDouble() * 0.4f;
                if (random.Next(20) == 0) right = (float)random.NextDouble() * 0.4f;
                time = frame * Frame;

                Assert.AreEqual(original.Update(time, left, right), detector.Update(time, left, right),
                    "frame " + frame);
            }
        }

        // One foot (or both) goes up and down over three quarters of the time, then both stand
        private int Lift(float leftPeak, float rightPeak, float seconds = 0.8f)
        {
            float moving = seconds * 0.75f;
            int steps = 0;
            for (float t = 0f; t < seconds - Frame / 2f; t += Frame)
            {
                float part = t < moving ? (float)Math.Sin(t / moving * Math.PI) : 0f;
                float left = OnTheFloor + (leftPeak - OnTheFloor) * part;
                float right = OnTheFloor + (rightPeak - OnTheFloor) * part;
                if (detector.Update(time += Frame, left, right)) steps++;
            }
            return steps;
        }

        // FakeWalkingController.DetectSteps from the SteamVR branch with the values saved in its scene,
        // kept here word for word as far as possible, to compare against
        private class OriginalRule
        {
            private const float stepThreshold = 0.2f;
            private const float cooldownTime = 0.001f;
            private const float stepDuration = 0.3f;

            private bool leftStepReady;
            private bool rightStepReady;
            private float lastStepTime = -1f;
            private bool isMoving;
            private float moveStartTime;

            public bool Update(float now, float leftY, float rightY)
            {
                if (isMoving && (now - moveStartTime) >= stepDuration) isMoving = false;
                if (isMoving) return false;

                bool leftUp = leftY > stepThreshold;
                bool rightUp = rightY > stepThreshold;

                if (leftUp && !leftStepReady && now - lastStepTime > cooldownTime) leftStepReady = true;
                if (rightUp && !rightStepReady && now - lastStepTime > cooldownTime) rightStepReady = true;

                bool step = (leftStepReady && rightUp && !leftUp) || (rightStepReady && leftUp && !rightUp);
                if (step)
                {
                    isMoving = true;
                    moveStartTime = now;
                    lastStepTime = now;
                    leftStepReady = false;
                    rightStepReady = false;
                }
                return step;
            }
        }
    }
}

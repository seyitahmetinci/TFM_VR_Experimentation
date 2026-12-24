using NUnit.Framework;

namespace TFM.ObstacleCourse.Tests
{
    public class StepGlideTests
    {
        private const float Frame = 1f / 90f;
        private const float Tolerance = 0.0001f;

        private StepGlide glide;

        [SetUp]
        public void SetUp()
        {
            glide = new StepGlide();
        }

        [Test]
        public void DoesNotMoveBeforeAStep()
        {
            Assert.AreEqual(0f, glide.Advance(1f));
        }

        [Test]
        public void OneStepCoversHalfAMetre()
        {
            glide.Start(0f);

            Assert.AreEqual(0.5f, MoveUntil(1f), Tolerance);
        }

        [Test]
        public void StartsGentlyAndIsHalfWayAtHalfTime()
        {
            glide.Start(0f);

            Assert.Less(glide.Advance(0.1f), 0.5f / 3f);
            glide.Start(0f);
            Assert.AreEqual(0.25f, glide.Advance(0.15f), Tolerance);
        }

        [Test]
        public void StopsWhenTheStepIsOver()
        {
            glide.Start(0f);
            MoveUntil(0.4f);

            Assert.AreEqual(0f, glide.Advance(0.5f));
        }

        private float MoveUntil(float end)
        {
            float metres = 0f;
            for (float time = Frame; time < end; time += Frame) metres += glide.Advance(time);
            return metres;
        }
    }
}

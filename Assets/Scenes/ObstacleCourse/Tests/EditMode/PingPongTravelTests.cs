using NUnit.Framework;

namespace TFM.ObstacleCourse.Tests
{
    // One slide takes 2 s and it waits 1 s at each end, so a full go and return takes 6 s
    public class PingPongTravelTests
    {
        private PingPongTravel travel;

        [SetUp]
        public void SetUp() => travel = new PingPongTravel(travelSeconds: 2f, pauseSeconds: 1f);

        [Test]
        public void WaitsAtTheFirstPlaceFirst()
        {
            Assert.AreEqual(0f, travel.Fraction(0f));
            Assert.AreEqual(0f, travel.Fraction(0.9f));
        }

        [Test]
        public void IsHalfWayHalfWayThroughTheSlide()
        {
            Assert.AreEqual(0.5f, travel.Fraction(2f), 0.001f);
        }

        [Test]
        public void WaitsAtTheSecondPlace()
        {
            Assert.AreEqual(1f, travel.Fraction(3.5f));
        }

        [Test]
        public void SlidesBackAndIsHalfWayAgain()
        {
            Assert.AreEqual(0.5f, travel.Fraction(5f), 0.001f);
        }

        [Test]
        public void StartsAgainAfterACycle()
        {
            Assert.AreEqual(6f, travel.CycleSeconds);
            Assert.AreEqual(0f, travel.Fraction(6.5f));
            Assert.AreEqual(travel.Fraction(2f), travel.Fraction(8f), 0.001f);
        }

        [Test]
        public void NeverLeavesTheRangeAndOnlyRisesDuringTheSlideOut()
        {
            float last = 0f;
            for (float time = 1f; time <= 3f; time += 0.05f)
            {
                float now = travel.Fraction(time);
                Assert.GreaterOrEqual(now, last);
                Assert.That(now, Is.InRange(0f, 1f));
                last = now;
            }
        }

        [Test]
        public void ATimeBeforeZeroStillGivesAPlace()
        {
            Assert.That(travel.Fraction(-1f), Is.InRange(0f, 1f));
        }
    }
}

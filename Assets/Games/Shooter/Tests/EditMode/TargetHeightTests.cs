using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class TargetHeightTests
    {
        private const float HalfHeight = 1.5f; // the target is a panel 3 m tall, centred on its middle
        private const float Floor = 0f;

        [Test]
        public void CentreHeight_HeadHighEnough_IsTheHeightOfTheHead()
        {
            Assert.AreEqual(1.7f, TargetHeight.CentreHeight(1.7f, HalfHeight, Floor), 0.0001f);
        }

        [Test]
        public void CentreHeight_HeadLowerThanHalfTheTarget_RaisesTheTargetSoItsBottomIsOnTheFloor()
        {
            // A seated player: the head is at 1.1 m, but a 3 m target centred there would go 0.4 m under the floor
            Assert.AreEqual(1.5f, TargetHeight.CentreHeight(1.1f, HalfHeight, Floor), 0.0001f);
        }

        [Test]
        public void CentreHeight_HeadExactlyHalfTheTarget_IsTheHeightOfTheHead()
        {
            Assert.AreEqual(1.5f, TargetHeight.CentreHeight(1.5f, HalfHeight, Floor), 0.0001f);
        }

        [Test]
        public void CentreHeight_FloorAboveZero_KeepsTheBottomOnThatFloor()
        {
            Assert.AreEqual(2.0f, TargetHeight.CentreHeight(1.0f, HalfHeight, 0.5f), 0.0001f);
        }
    }
}

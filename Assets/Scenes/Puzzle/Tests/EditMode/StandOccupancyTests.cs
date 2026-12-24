using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class StandOccupancyTests
    {
        private const float ReleaseDistance = 0.20f;

        [Test]
        public void IsInsideHoldArea_AtTheSnapPoint_ReturnsTrue()
        {
            Assert.IsTrue(StandOccupancy.IsInsideHoldArea(0f, ReleaseDistance));
        }

        [Test]
        public void IsInsideHoldArea_ExactlyAtTheLimit_ReturnsTrue()
        {
            Assert.IsTrue(StandOccupancy.IsInsideHoldArea(0.20f, ReleaseDistance));
        }

        [Test]
        public void IsInsideHoldArea_JustBeyondTheLimit_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.IsInsideHoldArea(0.21f, ReleaseDistance));
        }

        [Test]
        public void IsFree_NobodyThere_ReturnsTrue()
        {
            Assert.IsTrue(StandOccupancy.IsFree(false, false));
        }

        [Test]
        public void IsFree_HatSitsInTheHoldArea_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.IsFree(true, true));
        }

        [Test]
        public void IsFree_HatDriftedOutOfTheHoldArea_ReturnsTrue()
        {
            Assert.IsTrue(StandOccupancy.IsFree(true, false));
        }

        [Test]
        public void IsOccupiedByAnother_AnotherHatSitsThere_ReturnsTrue()
        {
            Assert.IsTrue(StandOccupancy.IsOccupiedByAnother(true, true, false));
        }

        [Test]
        public void IsOccupiedByAnother_TheSameHatIsPlacedAgain_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.IsOccupiedByAnother(true, true, true));
        }

        [Test]
        public void IsOccupiedByAnother_TheOtherHatDriftedAway_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.IsOccupiedByAnother(true, false, false));
        }

        [Test]
        public void IsOccupiedByAnother_NobodyThere_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.IsOccupiedByAnother(false, false, false));
        }

        [Test]
        public void ShouldForgetOccupant_HatDriftedOut_ReturnsTrue()
        {
            Assert.IsTrue(StandOccupancy.ShouldForgetOccupant(true, false));
        }

        [Test]
        public void ShouldForgetOccupant_HatStillThere_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.ShouldForgetOccupant(true, true));
        }

        [Test]
        public void ShouldForgetOccupant_NobodyThere_ReturnsFalse()
        {
            Assert.IsFalse(StandOccupancy.ShouldForgetOccupant(false, false));
        }
    }
}

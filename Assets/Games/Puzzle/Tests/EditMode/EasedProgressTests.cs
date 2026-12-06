using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class EasedProgressTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void Restart_WithSeconds_StartsAtZeroAndIsNotDone()
        {
            //Arrange
            var progress = new EasedProgress();
            //Act
            progress.Restart(0.2f);
            //Assert
            Assert.IsFalse(progress.IsDone);
            Assert.AreEqual(0f, progress.Eased, Tolerance);
        }

        // 0 seconds means "at once": the hat appears in the hand / on the stand without travelling
        [Test]
        public void Restart_WithZeroSeconds_IsDoneAtOnce()
        {
            var progress = new EasedProgress();
            progress.Restart(0f);
            Assert.IsTrue(progress.IsDone);
            Assert.AreEqual(1f, progress.Eased, Tolerance);
        }

        [Test]
        public void Restart_WithNegativeSeconds_IsDoneAtOnce()
        {
            var progress = new EasedProgress();
            progress.Restart(-1f);
            Assert.IsTrue(progress.IsDone);
        }

        [Test]
        public void NewProgress_IsDone_SoNothingMovesBeforeItIsStarted()
        {
            Assert.IsTrue(new EasedProgress().IsDone);
        }

        [Test]
        public void Advance_HalfTheTime_IsHalfWayAndNotDone()
        {
            //Arrange
            var progress = new EasedProgress();
            progress.Restart(0.2f);
            //Act
            progress.Advance(0.1f);
            //Assert
            Assert.IsFalse(progress.IsDone);
            Assert.AreEqual(0.5f, progress.Eased, Tolerance);
        }

        // Smooth start: a quarter of the time covers less than a quarter of the way (0.25 * 0.25 * (3 - 0.5) = 0.15625)
        [Test]
        public void Advance_AQuarterOfTheTime_CoversLessThanAQuarterOfTheWay()
        {
            var progress = new EasedProgress();
            progress.Restart(0.2f);
            progress.Advance(0.05f);
            Assert.AreEqual(0.15625f, progress.Eased, Tolerance);
        }

        [Test]
        public void Advance_PastTheEnd_StopsAtOneAndIsDone()
        {
            var progress = new EasedProgress();
            progress.Restart(0.2f);
            progress.Advance(5f);
            Assert.IsTrue(progress.IsDone);
            Assert.AreEqual(1f, progress.Eased, Tolerance);
        }

        [Test]
        public void Advance_InSeveralSmallSteps_ReachesTheEnd()
        {
            var progress = new EasedProgress();
            progress.Restart(0.2f);
            for (int i = 0; i < 20; i++) progress.Advance(0.0101f);
            Assert.IsTrue(progress.IsDone);
        }

        [Test]
        public void Restart_AfterItWasDone_StartsAgain()
        {
            var progress = new EasedProgress();
            progress.Restart(0.2f);
            progress.Advance(1f);
            progress.Restart(0.2f);
            Assert.IsFalse(progress.IsDone);
            Assert.AreEqual(0f, progress.Eased, Tolerance);
        }
    }
}

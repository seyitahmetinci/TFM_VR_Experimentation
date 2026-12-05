using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class CheckRulesTests
    {
        [Test]
        public void IsCorrectHat_HatTagAndRightName_ReturnsTrue()
        {
            Assert.IsTrue(CheckRules.IsCorrectHat(true, "Crown", "Crown"));
        }

        [Test]
        public void IsCorrectHat_WrongName_ReturnsFalse()
        {
            Assert.IsFalse(CheckRules.IsCorrectHat(true, "PoliceCap", "Crown"));
        }

        [Test]
        public void IsCorrectHat_RightNameButNotATaggedHat_ReturnsFalse()
        {
            Assert.IsFalse(CheckRules.IsCorrectHat(false, "Crown", "Crown"));
        }

        // The check compares the name as it is in the scene. A hat that still has "(Clone)" in its name is not counted.
        // This is how the button always counted; the verdict of each hat (HatNames.Clean) is a different rule.
        [Test]
        public void IsCorrectHat_NameWithClone_ReturnsFalse()
        {
            Assert.IsFalse(CheckRules.IsCorrectHat(true, "Crown(Clone)", "Crown"));
        }

        [Test]
        public void OwnStandIndex_HatOfTheSecondStand_ReturnsOne()
        {
            //Arrange
            var standHats = new[] { "Crown", "CowboyHat", "VikingHelmet" };
            //Act
            int index = CheckRules.OwnStandIndex("CowboyHat", standHats);
            //Assert
            Assert.AreEqual(1, index);
        }

        [Test]
        public void OwnStandIndex_HatWithoutAStand_ReturnsMinusOne()
        {
            //Arrange
            var standHats = new[] { "Crown", "CowboyHat" };
            //Act
            int index = CheckRules.OwnStandIndex("Sombrero", standHats);
            //Assert
            Assert.AreEqual(-1, index);
        }

        [Test]
        public void OwnStandIndex_TwoStandsWantTheSameHat_ReturnsTheFirst()
        {
            //Arrange
            var standHats = new[] { "Crown", "Crown" };
            //Act
            int index = CheckRules.OwnStandIndex("Crown", standHats);
            //Assert
            Assert.AreEqual(0, index);
        }

        [Test]
        public void OwnStandIndex_NoStands_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, CheckRules.OwnStandIndex("Crown", new string[0]));
        }

        [Test]
        public void AllHatsCorrect_AllFive_ReturnsTrue()
        {
            Assert.IsTrue(CheckRules.AllHatsCorrect(5, 5));
        }

        [Test]
        public void AllHatsCorrect_FourOfFive_ReturnsFalse()
        {
            Assert.IsFalse(CheckRules.AllHatsCorrect(4, 5));
        }

        [Test]
        public void AllHatsCorrect_NoStandsAtAll_ReturnsTrue()
        {
            // Nothing to get wrong: the old check (correct >= total) passed here too
            Assert.IsTrue(CheckRules.AllHatsCorrect(0, 0));
        }

        [Test]
        public void AccuracyPercent_EveryPlacementRight_Returns100()
        {
            Assert.AreEqual(100f, CheckRules.AccuracyPercent(5, 5), 0.001f);
        }

        [Test]
        public void AccuracyPercent_FourRightInFiveTries_Returns80()
        {
            Assert.AreEqual(80f, CheckRules.AccuracyPercent(5, 4), 0.001f);
        }

        [Test]
        public void AccuracyPercent_FiveRightInTenTries_Returns50()
        {
            Assert.AreEqual(50f, CheckRules.AccuracyPercent(10, 5), 0.001f);
        }

        [Test]
        public void AccuracyPercent_NothingPlaced_ReturnsZeroWithoutDividingByZero()
        {
            Assert.AreEqual(0f, CheckRules.AccuracyPercent(0, 0), 0.001f);
        }
    }
}

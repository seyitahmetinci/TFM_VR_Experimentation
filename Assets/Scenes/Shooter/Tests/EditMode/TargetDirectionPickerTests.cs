using NUnit.Framework;
using System;

namespace TFM.Shooter.Tests
{
    public class TargetDirectionPickerTests
    {
        private const float MinimumSeparation = 45f;

        // The smallest angle between two directions, from 0 to 180 (350 and -10 are 20 apart)
        private static float AngleBetween(float a, float b)
        {
            float difference = Math.Abs(a - b) % 360f;
            return difference > 180f ? 360f - difference : difference;
        }

        private static TargetDirectionPicker CreatePicker(params float[] randomNumbers)
        {
            int next = 0;
            return new TargetDirectionPicker(MinimumSeparation, () => randomNumbers[next++]);
        }

        [Test]
        public void Next_FirstDirectionWithTheMiddleRandomNumber_IsStraightAhead()
        {
            // Arrange: 0.5 is the middle of the circle, which is 0 degrees
            var picker = CreatePicker(0.5f);

            // Act
            float direction = picker.Next();

            // Assert
            Assert.AreEqual(0f, direction, 0.001f);
        }

        [Test]
        public void Next_FirstDirectionWithThreeQuartersRandomNumber_IsToTheRight()
        {
            // Arrange
            var picker = CreatePicker(0.75f);

            // Act
            float direction = picker.Next();

            // Assert
            Assert.AreEqual(90f, direction, 0.001f);
        }

        [Test]
        public void Next_SecondDirectionWithTheLowestRandomNumber_IsExactlyTheMinimumToTheRight()
        {
            // Arrange: first target straight ahead, then the first allowed place on the right
            var picker = CreatePicker(0.5f, 0f);
            picker.Next();

            // Act
            float direction = picker.Next();

            // Assert
            Assert.AreEqual(45f, direction, 0.001f);
        }

        [Test]
        public void Next_SecondDirectionWithAlmostTheHighestRandomNumber_IsJustBeforeTheMinimumToTheLeft()
        {
            // Arrange: the last allowed place goes round the back and ends 45 degrees left of the first target
            var picker = CreatePicker(0.5f, 0.99999f);
            picker.Next();

            // Act
            float direction = picker.Next();

            // Assert
            Assert.AreEqual(-45f, direction, 0.01f);
        }

        [Test]
        public void Next_GoingPastTheBackOfThePlayer_StaysInTheRange()
        {
            // Arrange: the first target is at 170 degrees, so the lowest allowed place is 215, which is -145
            var picker = CreatePicker((170f + 180f) / 360f, 0f);
            picker.Next();

            // Act
            float direction = picker.Next();

            // Assert
            Assert.AreEqual(-145f, direction, 0.001f);
        }

        [Test]
        public void Next_WithNoMinimum_CanPickTheSameDirectionAgain()
        {
            // Arrange
            int next = 0;
            var numbers = new[] { 0.5f, 0f };
            var picker = new TargetDirectionPicker(0f, () => numbers[next++]);
            float first = picker.Next();

            // Act
            float second = picker.Next();

            // Assert
            Assert.AreEqual(first, second, 0.001f);
        }

        [Test]
        public void Next_ManyTimes_NeverComesCloserToThePreviousThanTheMinimum()
        {
            // Arrange: a fixed seed, so the test gives the same answer every time
            var random = new Random(12345);
            var picker = new TargetDirectionPicker(MinimumSeparation, () => (float)random.NextDouble());
            float previous = picker.Next();

            for (int i = 0; i < 5000; i++)
            {
                // Act
                float direction = picker.Next();

                // Assert
                Assert.Greater(direction, -180f);
                Assert.LessOrEqual(direction, 180f);
                Assert.GreaterOrEqual(AngleBetween(direction, previous), MinimumSeparation - 0.01f);
                previous = direction;
            }
        }

        [Test]
        public void Next_ManyTimes_UsesTheWholeCircle()
        {
            // Arrange: the circle is cut into 8 slices of 45 degrees
            var random = new Random(777);
            var picker = new TargetDirectionPicker(MinimumSeparation, () => (float)random.NextDouble());
            var counts = new int[8];

            // Act
            for (int i = 0; i < 2000; i++)
            {
                float direction = picker.Next();
                int slice = (int)((direction + 180f) / 45f) % 8;
                counts[slice]++;
            }

            // Assert: every slice is used, a fair share each (2000 / 8 = 250), so none is rare or missing
            foreach (int count in counts)
            {
                Assert.Greater(count, 150);
                Assert.Less(count, 350);
            }
        }

        [Test]
        public void Constructor_MinimumOfAHalfCircleOrMore_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new TargetDirectionPicker(180f, () => 0f));
        }
    }
}

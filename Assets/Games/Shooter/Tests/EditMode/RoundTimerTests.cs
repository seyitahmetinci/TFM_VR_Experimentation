using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Shooter.Tests
{
    public class RoundTimerTests
    {
        [Test]
        public void Tick_FirstTick_AnnouncesTheWholeSecondsLeft()
        {
            // Arrange: a 3 second round
            var announced = new List<int>();
            var timer = new RoundTimer(durationSeconds: 3f);
            timer.SecondChanged += seconds => announced.Add(seconds);

            // Act: half a second passes, so 2.5 s are left
            timer.Tick(0.5f);

            // Assert
            CollectionAssert.AreEqual(new[] { 2 }, announced);
        }

        [Test]
        public void Tick_WithinTheSameSecond_AnnouncesItOnlyOnce()
        {
            // Arrange: a 3 second round
            var announced = new List<int>();
            var timer = new RoundTimer(durationSeconds: 3f);
            timer.SecondChanged += seconds => announced.Add(seconds);

            // Act: half a second passes, so 2.5 s are left
            timer.Tick(0.5f);
            timer.Tick(0.25f); // 2.25 s left, still the same second

            // Assert
            CollectionAssert.AreEqual(new[] { 2 }, announced);
        }

        [Test]
        public void Tick_CrossingIntoTheNextSecond_AnnouncesIt()
        {
            // Arrange: a 3 second round
            var announced = new List<int>();
            var timer = new RoundTimer(durationSeconds: 3f);
            timer.SecondChanged += seconds => announced.Add(seconds);

            // Act
            timer.Tick(0.5f);
            timer.Tick(1);

            // Assert
            CollectionAssert.AreEqual(new[] { 2, 1 }, announced);
        }

        [Test]
        public void Tick_ReachingTheEnd_AnnouncesZeroAndFinishesOnce()
        {
            // Arrange: a 3 second round
            var announced = new List<int>();
            var timer = new RoundTimer(durationSeconds: 3f);
            timer.SecondChanged += seconds => announced.Add(seconds);
            int finishedCount = 0;
            timer.Finished += () => finishedCount++;

            // Act
            timer.Tick(3f);

            // Assert
            Assert.AreEqual(1, finishedCount);
            CollectionAssert.AreEqual(new[] { 0 }, announced);
        }

        [Test]
        public void Tick_AfterFinishing_DoesNothing()
        {
            // Arrange: a 3 second round
            var announced = new List<int>();
            var timer = new RoundTimer(durationSeconds: 3f);
            timer.SecondChanged += seconds => announced.Add(seconds);
            int finishedCount = 0;
            timer.Finished += () => finishedCount++;

            // Act
            timer.Tick(3f);
            timer.Tick(1);
           
            // Assert
            Assert.AreEqual(1, finishedCount);
            CollectionAssert.AreEqual(new[] { 0 }, announced);
           
        }
    }
}

using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Shooter.Tests
{
    public class TargetSpawnerTests
    {
        [Test]
        public void Start_SpawnsOneTarget_ChosenByThePick()
        {
            // Arrange
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, pick: max => 2);
            var spawned = new List<int>();
            spawner.Spawned += index => spawned.Add(index);

            // Act
            spawner.Start(now: 0f);

            // Assert
            Assert.AreEqual(1, spawned.Count);
            Assert.AreEqual(2, spawned[0]);

        }
    }
}

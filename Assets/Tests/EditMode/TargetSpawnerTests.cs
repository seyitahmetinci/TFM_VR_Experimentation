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

        [Test]
        public void Update_BeforeTheTick_DoesNotSpawn()
        {
            // Arrange: same spawner as before, and start it at t = 0
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, pick: max => 2);
            var spawned = new List<int>();
            spawner.Spawned += index => spawned.Add(index);
            spawner.Start(now: 0f);

            // Act:     advance time to 3.99 s
            spawner.Update(3.99f);

            // Assert:  what should have been announced, in total?
            Assert.AreEqual(1, spawned.Count);
        }

        [Test]
        public void Update_AtTheTick_DoesNotSpawn()
        {
            // Arrange: same spawner as before, and start it at t = 0
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, pick: max => 2);
            var spawned = new List<int>();
            spawner.Spawned += index => spawned.Add(index);
            spawner.Start(now: 0f);

            // Act:     advance time to 4 s
            spawner.Update(4f);

            // Assert:  what should have been announced, in total?
            Assert.AreEqual(1, spawned.Count);
        }
    }
}

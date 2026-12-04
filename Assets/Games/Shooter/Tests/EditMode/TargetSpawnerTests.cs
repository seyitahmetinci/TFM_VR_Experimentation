using NUnit.Framework;
using System.Collections.Generic;

namespace TFM.Shooter.Tests
{
    public class TargetSpawnerTests
    {
        // A spawner that writes every announcement into the log
        private static TargetSpawner CreateSpawner(List<string> log)
        {
            var spawner = new TargetSpawner(respawnSeconds: 4f);
            spawner.Spawned += () => log.Add("spawn");
            spawner.Despawned += (reason, secondsVisible) => log.Add("despawn " + reason);
            return spawner;
        }

        [Test]
        public void Start_SpawnsOneTarget()
        {
            // Arrange
            var log = new List<string>();
            var spawner = CreateSpawner(log);

            // Act
            spawner.Start(now: 0f);

            // Assert
            CollectionAssert.AreEqual(new[] { "spawn" }, log);
        }

        [Test]
        public void Update_BeforeTheTick_DoesNotSpawn()
        {
            // Arrange: start at t = 0
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(now: 0f);

            // Act:     advance time to 3.99 s
            spawner.Update(3.99f);

            // Assert:  only the spawn from Start
            CollectionAssert.AreEqual(new[] { "spawn" }, log);
        }

        [Test]
        public void Update_AtTheTick_DoesNotSpawn()
        {
            // Arrange: start at t = 0
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(now: 0f);

            // Act:     advance time to exactly 4 s (the check is "strictly greater")
            spawner.Update(4f);

            // Assert:  only the spawn from Start
            CollectionAssert.AreEqual(new[] { "spawn" }, log);
        }

        [Test]
        public void Update_AfterTheTick_DespawnsWithTimeoutAndSpawnsNext()
        {
            // Arrange: start at t = 0
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(now: 0f);

            // Act:     advance time to just past 4 s
            spawner.Update(4.01f);

            // Assert
            CollectionAssert.AreEqual(new[] { "spawn", "despawn Timeout", "spawn" }, log);
        }

        [Test]
        public void Update_AfterALateTick_CountsFromWhenItWasProcessed()
        {
            // Arrange: create the spawner and start it at 0
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(0f);

            // Act 1: process the first tick late, at 4.02
            spawner.Update(4.02f);

            // The late tick spawned a second target. The next swap must be
            // 4 s after the tick was processed (4.02 + 4 = 8.02),
            // not 4 s after it was due (4.00 + 4 = 8.00).

            // Act 2: 8.01 is past 8.00 but not yet past 8.02
            spawner.Update(8.01f);

            // Assert: still only the spawns from Start and from the late tick
            Assert.AreEqual(2, log.FindAll(entry => entry == "spawn").Count);

            // Act 3: 8.03 is past 8.02
            spawner.Update(8.03f);

            // Assert: now the third target has spawned
            Assert.AreEqual(3, log.FindAll(entry => entry == "spawn").Count);
        }

        [Test]
        public void HandleHit_VisibleTarget_DespawnsWithHitAndSecondsVisible()
        {
            // Arrange
            var spawner = new TargetSpawner(respawnSeconds: 4f);
            var reasons = new List<DespawnReason>();
            float secondsVisible = 0f;
            spawner.Despawned += (reason, seconds) =>
            {
                reasons.Add(reason);
                secondsVisible = seconds;
            };

            // Act: start at 10, then hit 1.5 seconds later
            spawner.Start(10);
            spawner.HandleHit(11.5f);

            // Assert: how many despawns, with which reason, and how many seconds?
            Assert.AreEqual(1, reasons.Count);                      // it despawned once
            Assert.AreEqual(DespawnReason.Hit, reasons[0]);         // because of a hit
            Assert.AreEqual(1.5f, secondsVisible, 0.001f);          // after 1.5 seconds
        }

        [Test]
        public void Update_AfterAHit_SpawnsNextWithoutSecondDespawn()
        {
            // Arrange
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(now: 0f);

            // Act: first the hit, then the tick
            spawner.HandleHit(1.5f);
            spawner.Update(4.01f);

            // Assert: the target was already gone, so the tick only spawns
            CollectionAssert.AreEqual(new[] { "spawn", "despawn Hit", "spawn" }, log);
        }

        [Test]
        public void HandleHit_AlreadyHit_IsIgnored()
        {
            // Arrange
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(now: 0f);

            // Act
            spawner.HandleHit(1.5f);
            spawner.HandleHit(1.5f);

            // Assert: one despawn only
            CollectionAssert.AreEqual(new[] { "spawn", "despawn Hit" }, log);
        }

        [Test]
        public void Update_AfterAHitBeforeTheTick_DoesNotSpawn()
        {
            // Arrange
            var log = new List<string>();
            var spawner = CreateSpawner(log);
            spawner.Start(now: 0f);

            // Act
            spawner.HandleHit(1.5f);
            spawner.Update(3.99f);

            // Assert
            CollectionAssert.AreEqual(new[] { "spawn", "despawn Hit" }, log);
        }
    }
}

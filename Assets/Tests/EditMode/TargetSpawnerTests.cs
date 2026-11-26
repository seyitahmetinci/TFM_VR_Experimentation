using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Shooter.Tests
{
    public class TargetSpawnerTests
    {
        private static TargetSpawner CreateSpawner(List<int> spawned)
        {
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, chooseTargetIndex: count => 2);
            spawner.Spawned += index => spawned.Add(index);
            return spawner;
        }

        [Test]
        public void Start_SpawnsOneTarget_ChosenByThePick()
        {
            // Arrange
            var spawned = new List<int>();
            var spawner = CreateSpawner(spawned);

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
            var spawned = new List<int>();
            var spawner = CreateSpawner(spawned);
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
            var spawned = new List<int>();
            var spawner = CreateSpawner(spawned);
            
            spawner.Start(now: 0f);

            // Act:     advance time to 4 s
            spawner.Update(4f);

            // Assert:  what should have been announced, in total?
            Assert.AreEqual(1, spawned.Count);
        }

        [Test]
        public void Update_AfterTheTick_DespawnsWithTimeoutAndSpawnsNext()
        {
            // Arrange: same spawner as before, and start it at t = 0
            var picks = new Queue<int>(new[] { 2, 5 });
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, chooseTargetIndex: count => picks.Dequeue());
            var log = new List<string>();
            spawner.Spawned += index => log.Add("spawn " + index);
            spawner.Despawned += (index, reason, secondsVisible) => log.Add("despawn " + index + " " + reason);
            spawner.Start(now: 0f);

            // Act:     advance time to just past 4 s
            spawner.Update(4.01f);

            // Assert:  what should have been announced, in total?
            var expected = new List<string>()
            {
                "spawn 2",
                "despawn 2 Timeout",
                "spawn 5"
            };
            CollectionAssert.AreEqual(expected, log);
        }

        [Test]
        public void Update_WhenSameIndexIsChosen_SpawnsTheLastTargetInstead()
        {
            // Arrange: the pick always returns 2
            var spawned = new List<int>();
            var spawner = CreateSpawner(spawned);
            spawner.Start(0f);

            // Act
            spawner.Update(4.01f);

            // Assert: 2 cannot repeat, so the last target (5) appears
            CollectionAssert.AreEqual(new[] { 2, 5 }, spawned);
        }

        [Test]
        public void Spawn_PicksFromAllTargetsFirst_ThenFromOneFewer()
        {
            // Arrange: remember what the pick was asked for
            var askedFor = new List<int>();
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f,
                chooseTargetIndex: count => { askedFor.Add(count); return 2; });

            // Act
            spawner.Start(0f);
            spawner.Update(4.01f);

            // Assert
            CollectionAssert.AreEqual(new[] { 6, 5 }, askedFor);
        }

        [Test]
        public void Update_AfterALateTick_CountsFromWhenItWasProcessed()
        {
            // Arrange: create the spawner and start it at 0
            var spawned = new List<int>();
            var spawner = CreateSpawner(spawned);
            spawner.Start(0f);

            // Act 1: process the first tick late, at 4.02
            spawner.Update(4.02f);

            // The late tick spawned a second target. The next swap must be
            // 4 s after the tick was processed (4.02 + 4 = 8.02),
            // not 4 s after it was due (4.00 + 4 = 8.00).

            // Act 2: 8.01 is past 8.00 but not yet past 8.02
            spawner.Update(8.01f);

            // Assert: still only the spawns from Start and from the late tick
            Assert.AreEqual(2, spawned.Count);

            // Act 3: 8.03 is past 8.02
            spawner.Update(8.03f);

            // Assert: now the third target has spawned
            Assert.AreEqual(3, spawned.Count);
        }

        [Test]
        public void HandleHit_VisibleTarget_DespawnsWithHitAndSecondsVisible()
        {
            // Arrange
            var spawner = CreateSpawner(new List<int>());
            var reasons = new List<DespawnReason>();
            float secondsVisible = 0f;
            spawner.Despawned += (index, reason, seconds) =>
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
            // Arrange: copy from the AfterTheTick test (queue, spawner, log, both listeners,Start)
            var picks = new Queue<int>(new[] { 2, 5 });
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, chooseTargetIndex: count => picks.Dequeue());
            var log = new List<string>();
            spawner.Spawned += index => log.Add("spawn " + index);
            spawner.Despawned += (index, reason, secondsVisible) => log.Add("despawn " + index + " " + reason);
            spawner.Start(now: 0f);

            // Act: first the hit, then the tick (use the clock times in the table)
            spawner.HandleHit(1.5f);
            spawner.Update(4.01f);

            // Assert: the three entries in the "Announced" column
            var expected = new List<string>()
            {
                "spawn 2",
                "despawn 2 Hit",
                "spawn 5"
            };
            CollectionAssert.AreEqual(expected, log);
        }

        [Test]
        public void HandleHit_AlreadyHit_IsIgnored()
        {
            // Arrange
            var picks = new Queue<int>(new[] { 2, 5 });
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, chooseTargetIndex: count => picks.Dequeue());
            var log = new List<string>();
            spawner.Spawned += index => log.Add("spawn " + index);
            spawner.Despawned += (index, reason, secondsVisible) => log.Add("despawn " + index + " " + reason);
            spawner.Start(now: 0f);


            // Act
            spawner.HandleHit(1.5f);
            spawner.HandleHit(1.5f);

            // Assert: the two entries in the "Announced" column
            var expected = new List<string>()
            {
                "spawn 2",
                "despawn 2 Hit",
            };
            CollectionAssert.AreEqual(expected, log);

        }

        [Test]
        public void Update_AfterAHitBeforeTheTick_DoesNotSpawn()
        {
            // Arrange
            var picks = new Queue<int>(new[] { 2, 5 });
            var spawner = new TargetSpawner(targetCount: 6, respawnSeconds: 4f, chooseTargetIndex: count => picks.Dequeue());
            var log = new List<string>();
            spawner.Spawned += index => log.Add("spawn " + index);
            spawner.Despawned += (index, reason, secondsVisible) => log.Add("despawn " + index + " " + reason);
            spawner.Start(now: 0f);

            // Act
            spawner.HandleHit(1.5f);
            spawner.Update(3.99f);

            // Assert: the two entries in the "Announced" column
            var expected = new List<string>()
            {
                "spawn 2",
                "despawn 2 Hit",
            };
            CollectionAssert.AreEqual(expected, log);

        }

    }
}

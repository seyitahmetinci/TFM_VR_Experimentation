using System;

namespace TFM.Shooter
{
    /// <summary>
    /// Decides WHEN a target spawns and WHICH one. Plain C#: no Unity types,
    /// so it can be tested without running the game.
    /// </summary>
    public class TargetSpawner
    {
        private readonly int targetCount;
        private readonly float respawnSeconds;
        private readonly Func<int, int> chooseTargetIndex;

        /// <summary>Raised with the index of the target that must appear.</summary>
        public event Action<int> Spawned;

        /// <summary>Raised with the index of the target that must disappear.</summary>
        public event Action<int, DespawnReason> Despawned;

        private int currentTarget;
        private float nextTick;

        public TargetSpawner(int targetCount, float respawnSeconds, Func<int, int> chooseTargetIndex)
        {
            this.targetCount = targetCount;
            this.respawnSeconds = respawnSeconds;
            this.chooseTargetIndex = chooseTargetIndex;
        }

        public void Start(float now)
        {
            Spawn(now);
        }

        public void Update(float now)
        {
            if(now > nextTick)
            {
                Despawned?.Invoke(currentTarget, DespawnReason.Timeout);
                Spawn(now);
            }
        }

        private void Spawn(float now)
        {
            currentTarget = chooseTargetIndex(targetCount);
            Spawned?.Invoke(currentTarget);
            nextTick = now + respawnSeconds;
        }
    }

    public enum DespawnReason { Hit, Timeout}
}

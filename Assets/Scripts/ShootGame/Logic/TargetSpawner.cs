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
        public event Action<int, DespawnReason, float> Despawned; // index, reason, seconds visible

        private int currentTarget;
        private float nextTick;
        private float spawnedAt;
        private bool isTargetVisible;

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
                if (isTargetVisible)  // only for the timeout announcement
                {
                    Despawn(now, DespawnReason.Timeout);
                }
                Spawn(now);  // always spawn after respawn timer expired
            }
        }

        private void Spawn(float now)
        {
            currentTarget = chooseTargetIndex(targetCount);
            Spawned?.Invoke(currentTarget);
            nextTick = now + respawnSeconds;
            spawnedAt = now;
            isTargetVisible = true;
        }

        private void Despawn(float now, DespawnReason despawnReason)
        {
            float secondsVisible = now - spawnedAt;
            Despawned?.Invoke(currentTarget, despawnReason, secondsVisible);
            isTargetVisible = false;
        }

        public void HandleHit(float now)
        {
            if (!isTargetVisible) return; // This is to prevent hitting a target twice ( will avoid counting score twice)

            Despawn(now, DespawnReason.Hit);
        }
    }

    public enum DespawnReason { Hit, Timeout}
}

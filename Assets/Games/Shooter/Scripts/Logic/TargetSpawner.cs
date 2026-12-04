using System;

namespace TFM.Shooter
{
    /// <summary>
    /// Decides WHEN the target appears and disappears. WHERE it appears is not decided here.
    /// Plain C#: no Unity types, so it can be tested without running the game.
    /// </summary>
    public class TargetSpawner
    {
        private readonly float respawnSeconds;

        /// <summary>Raised when the target must appear.</summary>
        public event Action Spawned;

        /// <summary>Raised when the target must disappear, with the reason and the seconds it was visible.</summary>
        public event Action<DespawnReason, float> Despawned;

        private float nextTick;
        private float spawnedAt;
        private bool isTargetVisible;

        public TargetSpawner(float respawnSeconds)
        {
            this.respawnSeconds = respawnSeconds;
        }

        public void Start(float now)
        {
            Spawn(now);
        }

        public void Update(float now)
        {
            if (now > nextTick)
            {
                if (isTargetVisible) // only for the timeout announcement
                {
                    Despawn(now, DespawnReason.Timeout);
                }
                Spawn(now); // always spawn after respawn timer expired
            }
        }

        private void Spawn(float now)
        {
            Spawned?.Invoke();
            nextTick = now + respawnSeconds;
            spawnedAt = now;
            isTargetVisible = true;
        }

        private void Despawn(float now, DespawnReason despawnReason)
        {
            float secondsVisible = now - spawnedAt;
            Despawned?.Invoke(despawnReason, secondsVisible);
            isTargetVisible = false;
        }

        public void HandleHit(float now)
        {
            if (!isTargetVisible) return; // This is to prevent hitting a target twice ( will avoid counting score twice)

            Despawn(now, DespawnReason.Hit);
        }
    }

    public enum DespawnReason { Hit, Timeout }
}

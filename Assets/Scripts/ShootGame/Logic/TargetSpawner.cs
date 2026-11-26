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
        private readonly Func<int, int> pick;

        /// <summary>Raised with the index of the target that must appear.</summary>
        public event Action<int> Spawned;

        public TargetSpawner(int targetCount, float respawnSeconds, Func<int, int> pick)
        {
            this.targetCount = targetCount;
            this.pick = pick;
        }

        public void Start(float now)
        {
            Spawned?.Invoke(pick(targetCount));
        }

        public void Update(float time)
        {

        }
    }
}

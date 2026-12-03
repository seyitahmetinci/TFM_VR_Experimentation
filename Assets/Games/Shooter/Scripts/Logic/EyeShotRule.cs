namespace TFM.Shooter
{
    /// <summary>
    /// Decides when the eye gun may shoot: only while the player looks at a target, and not more
    /// often than once per cooldown. Plain C#, so it can be tested without Unity or a headset.
    /// </summary>
    public class EyeShotRule
    {
        private readonly float secondsBetweenShots;
        private float lastShotAt = float.NegativeInfinity;   // nothing shot yet

        public EyeShotRule(float secondsBetweenShots)
        {
            this.secondsBetweenShots = secondsBetweenShots;
        }

        /// <summary>
        /// Returns true if a shot should be fired now. A shot that is refused does not start
        /// the cooldown; only a shot that is fired does.
        /// </summary>
        public bool TryShoot(float now, bool lookingAtTarget)
        {
            if (!lookingAtTarget) return false;
            if (now - lastShotAt < secondsBetweenShots) return false;

            lastShotAt = now;
            return true;
        }
    }
}

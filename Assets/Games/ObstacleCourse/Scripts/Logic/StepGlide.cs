namespace TFM.ObstacleCourse
{
    /// <summary>
    /// The forward movement of one step: it starts gently, speeds up and slows down again. Length, duration
    /// and curve are those of the original SteamVR version.
    /// </summary>
    public class StepGlide
    {
        private readonly float length;
        private readonly float seconds;

        private bool isStepping;
        private float started;
        private float covered;

        public StepGlide(float length = 0.5f, float seconds = 0.3f)
        {
            this.length = length;
            this.seconds = seconds;
        }

        public void Start(float time)
        {
            isStepping = true;
            started = time;
            covered = 0f;
        }

        /// <summary>The metres to move since the last call. Zero between steps.</summary>
        public float Advance(float time)
        {
            if (!isStepping) return 0f;

            float part = (time - started) / seconds;
            if (part >= 1f)
            {
                part = 1f;
                isStepping = false;
            }

            float reached = length * part * part * (3f - 2f * part);
            float metres = reached - covered;
            covered = reached;
            return metres;
        }
    }
}

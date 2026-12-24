namespace TFM.Shooter
{
    public enum ShooterVersion { Basic, SpatialSound, Voice, EyeControl }

    public static class ShooterVersions
    {
        /// <summary>Turns the name saved by the menu into a version. Unknown names mean Basic.</summary>
        public static ShooterVersion FromMenuName(string menuName)
        {
            switch (menuName)
            {
                case "V1_Basic_Version":
                    return ShooterVersion.Basic;
                case "V2_Spatial_Sound":
                    return ShooterVersion.SpatialSound;
                case "V3_Voice_Control":
                    return ShooterVersion.Voice;
                case "V4_Eye_Control":
                    return ShooterVersion.EyeControl;
                default: return ShooterVersion.Basic;
            }
        }
    }
}
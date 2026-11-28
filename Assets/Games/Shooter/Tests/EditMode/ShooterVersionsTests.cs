using NUnit.Framework;

namespace TFM.Shooter.Tests
{
    public class ShooterVersionsTests
    {
        [TestCase("", ShooterVersion.Basic)]
        [TestCase("V1_Basic_Version", ShooterVersion.Basic)]
        [TestCase("V2_Spatial_Sound", ShooterVersion.SpatialSound)]
        [TestCase("V3_Voice_Control", ShooterVersion.Voice)]
        [TestCase("V4_Eye_Control", ShooterVersion.EyeControl)]
        public void FromMenuName_ReturnsTheMatchingVersion(string menuName, ShooterVersion expected)
        {
            Assert.AreEqual(expected, ShooterVersions.FromMenuName(menuName));
        }
    }
}
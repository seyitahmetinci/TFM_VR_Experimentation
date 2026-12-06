using System;

namespace TFM.Shooter
{
    /// <summary>
    /// The height of the middle of the target. Plain C#: no Unity types, so it can be tested without
    /// running the game.
    /// The target is at the height of the head, so it is at eye level. The one exception is a head so
    /// low that the target would go into the floor (a seated player, or a short one in a tall target):
    /// then the target is raised just enough for its bottom edge to rest on the floor.
    /// </summary>
    public static class TargetHeight
    {
        public static float CentreHeight(float headHeight, float targetHalfHeight, float floorHeight)
        {
            return Math.Max(headHeight, floorHeight + targetHalfHeight);
        }
    }
}

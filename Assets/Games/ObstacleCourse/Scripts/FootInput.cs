using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>How the Walk version is walked in the headset.</summary>
public enum WalkMethod
{
    ArmSwing,
    FootTrackers,
    ControllersAsFeet // only for trying foot walking without trackers, in the editor
}

/// <summary>
/// The heights of the player's feet. Whether there is anything to measure them with also decides how the
/// Walk version is walked: with two foot trackers if they are there, otherwise by swinging the arms.
/// </summary>
public class FootInput
{
    // Switched on from the TFM menu of the editor
    public const string ControllersAsFeetSetting = "TFM.ControllersAsFeet";

    private const string LeftTracker = "<" + ViveFootTrackerProfile.LeftLayout + ">/devicePose/position";
    private const string RightTracker = "<" + ViveFootTrackerProfile.RightLayout + ">/devicePose/position";
    private const string LeftController = "<XRController>{LeftHand}/devicePosition";
    private const string RightController = "<XRController>{RightHand}/devicePosition";

    // Roughly how high a tracker sits above the floor on a foot that is standing
    private const float TrackerOnTheFloor = 0.08f;

    private readonly Foot left;
    private readonly Foot right;

    public static WalkMethod Method
    {
        get
        {
            if (IsTracked(LeftTracker) && IsTracked(RightTracker)) return WalkMethod.FootTrackers;
#if UNITY_EDITOR
            if (UnityEditor.EditorPrefs.GetBool(ControllersAsFeetSetting)
                && Find(LeftController) != null && Find(RightController) != null) return WalkMethod.ControllersAsFeet;
#endif
            return WalkMethod.ArmSwing;
        }
    }

    public FootInput(WalkMethod method)
    {
        bool areControllers = method == WalkMethod.ControllersAsFeet;
        left = new Foot(areControllers ? LeftController : LeftTracker, areControllers);
        right = new Foot(areControllers ? RightController : RightTracker, areControllers);
    }

    public float LeftHeight(float time) => left.Height(time);

    public float RightHeight(float time) => right.Height(time);

    private static InputControl<Vector3> Find(string path) => InputSystem.FindControl(path) as InputControl<Vector3>;

    // A tracker that is listed but not seen reports no position at all
    private static bool IsTracked(string path)
    {
        InputControl<Vector3> position = Find(path);
        return position != null && position.ReadValue() != Vector3.zero;
    }

    private class Foot
    {
        // A controller is held far above the floor, so its lowest recent height stands for the floor
        private const float RestMemorySeconds = 3f;

        private readonly string path;
        private InputControl<Vector3> position;
        private readonly bool isHeldInTheHand;
        private readonly Queue<(float time, float height)> recent = new Queue<(float, float)>();

        public Foot(string path, bool isHeldInTheHand)
        {
            this.path = path;
            this.isHeldInTheHand = isHeldInTheHand;
            position = Find(path);
        }

        public float Height(float time)
        {
            // A device can drop out in the middle of a run: that foot counts as down until it is back
            if (position == null || !position.device.added) position = Find(path);
            if (position == null) return 0f;

            float height = position.ReadValue().y;
            if (!isHeldInTheHand) return height;

            recent.Enqueue((time, height));
            while (recent.Peek().time < time - RestMemorySeconds) recent.Dequeue();

            float lowest = height;
            foreach (var sample in recent) lowest = Mathf.Min(lowest, sample.height);
            return TrackerOnTheFloor + height - lowest;
        }
    }
}

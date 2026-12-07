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

    private const string LeftTracker = "<XRViveTracker>{LeftFoot}/devicePosition";
    private const string RightTracker = "<XRViveTracker>{RightFoot}/devicePosition";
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
            if (Find(LeftTracker) != null && Find(RightTracker) != null) return WalkMethod.FootTrackers;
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
        left = new Foot(Find(areControllers ? LeftController : LeftTracker), areControllers);
        right = new Foot(Find(areControllers ? RightController : RightTracker), areControllers);
    }

    public float LeftHeight(float time) => left.Height(time);

    public float RightHeight(float time) => right.Height(time);

    private static InputControl<Vector3> Find(string path) => InputSystem.FindControl(path) as InputControl<Vector3>;

    private class Foot
    {
        // A controller is held far above the floor, so its lowest recent height stands for the floor
        private const float RestMemorySeconds = 3f;

        private readonly InputControl<Vector3> position;
        private readonly bool isHeldInTheHand;
        private readonly Queue<(float time, float height)> recent = new Queue<(float, float)>();

        public Foot(InputControl<Vector3> position, bool isHeldInTheHand)
        {
            this.position = position;
            this.isHeldInTheHand = isHeldInTheHand;
        }

        public float Height(float time)
        {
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

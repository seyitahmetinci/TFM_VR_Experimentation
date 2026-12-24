using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Input;
using PoseControl = UnityEngine.InputSystem.XR.PoseControl;

/// <summary>A tracker strapped to a foot: all it has is where it is.</summary>
[Preserve, InputControlLayout(displayName = "Vive Foot Tracker (OpenXR)")]
public class ViveFootTracker : OpenXRDevice
{
    [Preserve, InputControl(offset = 0, usage = "Device")]
    public PoseControl devicePose { get; private set; }

    protected override void FinishSetup()
    {
        base.FinishSetup();
        devicePose = GetChildControl<PoseControl>("devicePose");
    }
}

/// <summary>
/// Adds the two foot trackers to OpenXR, which Unity's package does not include. The runtime has to be
/// SteamVR, with one Vive Tracker given the Left Foot role and another the Right Foot role.
/// On a runtime without tracker support the feature switches itself off.
/// </summary>
#if UNITY_EDITOR
[UnityEditor.XR.OpenXR.Features.OpenXRFeature(UiName = "Vive Foot Trackers (TFM)",
    BuildTargetGroups = new[] { UnityEditor.BuildTargetGroup.Standalone },
    Company = "TFM",
    Desc = "Two Vive Trackers with the Left Foot and Right Foot roles, for walking in the Obstacle Course.",
    Version = "0.0.1",
    OpenxrExtensionStrings = Extension,
    Category = UnityEditor.XR.OpenXR.Features.FeatureCategory.Interaction,
    FeatureId = Id)]
#endif
public class ViveFootTrackerProfile : OpenXRInteractionFeature
{
    public const string Id = "com.tfm.openxr.feature.input.vivefoottrackers";

    // The names of the two devices in the Input System
    public const string LeftLayout = "ViveTrackerLeftFoot";
    public const string RightLayout = "ViveTrackerRightFoot";

    // The names the devices are given, by which the Input System recognises them. They must not start
    // with "Vive Tracker", or a built-in layout for another plugin takes the devices over.
    public const string LeftProduct = "Left Foot Tracker OpenXR";
    public const string RightProduct = "Right Foot Tracker OpenXR";

    private const string Extension = "XR_HTCX_vive_tracker_interaction";
    private const string Profile = "/interaction_profiles/htc/vive_tracker_htcx";

    protected override bool OnInstanceCreate(ulong instance)
    {
        // Registering the trackers on a runtime that does not know them would stop all controller input
        return OpenXRRuntime.IsExtensionEnabled(Extension) && base.OnInstanceCreate(instance);
    }

    protected override void RegisterDeviceLayout()
    {
        Register(LeftLayout, LeftProduct);
        Register(RightLayout, RightProduct);
    }

    protected override void UnregisterDeviceLayout()
    {
        InputSystem.RemoveLayout(LeftLayout);
        InputSystem.RemoveLayout(RightLayout);
    }

    protected override InteractionProfileType GetInteractionProfileType() => InteractionProfileType.Device;

    protected override string GetDeviceLayoutName() => LeftLayout;

    protected override void RegisterActionMapsWithRuntime()
    {
        AddFoot("vivetrackerleftfoot", LeftProduct, "/user/vive_tracker_htcx/role/left_foot");
        AddFoot("vivetrackerrightfoot", RightProduct, "/user/vive_tracker_htcx/role/right_foot");
    }

    private static void Register(string layout, string product)
    {
        InputSystem.RegisterLayout(typeof(ViveFootTracker), layout,
            new InputDeviceMatcher().WithInterface("^(XRInput)").WithProduct(product));
    }

    private void AddFoot(string name, string product, string userPath)
    {
        AddActionMap(new ActionMapConfig
        {
            name = name,
            localizedName = product,
            desiredInteractionProfile = Profile,
            manufacturer = "HTC",
            serialNumber = "",
            deviceInfos = new List<DeviceConfig>
            {
                new DeviceConfig { characteristics = InputDeviceCharacteristics.TrackedDevice, userPath = userPath }
            },
            actions = new List<ActionConfig>
            {
                new ActionConfig
                {
                    name = "devicePose",
                    localizedName = "Device Pose",
                    type = ActionType.Pose,
                    usages = new List<string> { "Device" },
                    bindings = new List<ActionBinding>
                    {
                        new ActionBinding { interactionPath = "/input/grip/pose", interactionProfileName = Profile }
                    }
                }
            }
        });
    }
}

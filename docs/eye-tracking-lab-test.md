# Eye tracking test at the lab (Shooter version 4)

> **Result, 4 December 2026:** test A (SRanipal) works after the eye calibration of the headset (`Eye tracker: WORKING`); test B (OpenXR) gave `eye device found, not tracking`. Decision taken: SRanipal is kept and the OpenXR route was removed. Test B below is kept only as a record; its steps no longer apply because the OpenXR choice is gone.

Goal: find out which way of reading the eyes works with the Vive Pro Eye in this project, SRanipal or OpenXR, so the other one can be deleted. Nothing in the eye gun has been tried with a real headset yet; this page lists what to try and what each result means.

## Before starting

1. Headset connected, SteamVR running and the headset tracked.
2. The SRanipal runtime (SR_Runtime) installed and running (its tray icon is there). Do the eye calibration of the Vive Pro Eye first.
3. For test B: SteamVR must be the OpenXR runtime (SteamVR settings, Developer, "Set SteamVR as OpenXR runtime"). The first lines of the console show which runtime Unity loaded.
4. The project open in Unity, branch `devendra_unity6-upgrade`. The version-4 button only appears in VR mode, so choose VR on the mode screen.

## How to reach the round

Start menu, log in, choose VR, walk to pad A in the room, press **Eye Control**. The console must show `[EyeGun] Eye tracker: ...` within a second or two.

## Test A: SRanipal (the default)

The setting is already right: `EyeGun`, `Gaze Source Kind` = SRanipal.

| What you see in the console | What it means |
|---|---|
| `[EyeGun] Eye tracker: WORKING. XR loader: ...` | SRanipal works under OpenXR in Unity 6. Look at a target: one bullet should fly along your gaze, at most once per second. |
| `[EyeGun] Eye tracker: ERROR` or `[SRanipal] Initial Eye : RUNTIME_NOT_FOUND` | The SRanipal runtime is not running or not found. Check the tray icon, restart it, try again. |
| The status stays at `START` (never reaches `WORKING`) or shows `NOT_SUPPORT` | Write down the exact text. The eye tracker is not available through SRanipal in this setup. (The SDK's statuses are `STOP`, `START`, `WORKING`, `ERROR` and `NOT_SUPPORT`.) |

Write down: does the bullet leave where you look? Do small targets still get hit? Is there a delay?

## Test B: OpenXR eye gaze

1. Stop Play mode.
2. Open `Assets/Scenes/Shooter/Prefabs/XR Origin (XR Rig) - ShooterScene.prefab`, select the child `EyeGun`, set `Gaze Source Kind` to **OpenXR**.
3. Play again and go to the same round.

| What you see | What it means |
|---|---|
| `OPENXR: tracking` | OpenXR eye gaze works. Check that the bullet follows your eyes, not only your head. |
| `OPENXR: eye device found, not tracking` | The runtime offers the device but gives no gaze: calibration missing, or the eyes are not found. Calibrate and try again. |
| `OPENXR: no eye device (the runtime does not offer eye gaze)` | This OpenXR runtime does not offer eye gaze for the Vive Pro Eye. Test B has failed; see below. |

If the status is `no eye device`, also open **Window, Analysis, Input Debugger** and look for a device called `EyeGaze`. If there is none, the runtime is the limit, not our code.

## Test C: only if A and B both fail

Set `Gaze Source Kind` to **HeadDirectionForTesting**. The gun then shoots whatever the head points at. This shows that everything else works (bullets, hits, score, log), so a failure is only about the eyes.

## Decision

| Result | What to do |
|---|---|
| B works | Keep OpenXR. Delete `SRanipalGazeSource`, the SRanipal Eye Framework object on the VR rig and the `USE_SRANIPAL` branch of the eye gun. |
| B fails, A works | Keep SRanipal. Delete `OpenXRGazeSource` and the OpenXR setting `Eye Gaze Interaction Profile`. |
| Both work | Prefer OpenXR if the accuracy is the same (one less dependency). |
| Both fail | Eye tracking in this project needs another route (for example the VIVE OpenXR plugin's eye tracker). Send the exact console lines. |

## After the test

- Set `Gaze Source Kind` back to **SRanipal** and do not commit the prefab with another value unless that is the decision.
- Send back the console lines of each test and what you saw. Those lines decide the next step.
- Eye tracking data is sensitive: do not store or share raw gaze data without the participants' consent.

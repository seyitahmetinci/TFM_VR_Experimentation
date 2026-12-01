# Changes since the Unity 6 upgrade

Branch: `devendra_unity6-upgrade`. Covers the work from 25 to 28 November 2026, starting with commit `7e7ed4d`.

Testing was in the Unity editor, mostly in **Desktop mode**. On 28 November the Shooter basic, spatial sound and voice variants were also played in VR mode with the XR Interaction Simulator. **No headset has been used.**

For the exact change behind an entry, run `git show <commit>`.

## 1. Changes that can affect behaviour or data

Read this section before comparing new experiment data with old data.

| Change | Before | Now | Commit | Status |
|---|---|---|---|---|
| Unity upgrade (all games) | Unity 2022.3 | Unity 6000.5.5f1, with newer URP, XR Interaction Toolkit, Netcode and Input System | `7e7ed4d` | Effect on timing and visuals **not measured** |
| Second hit on a target (Shooter) | Nothing prevented a second point on the same target | Only the first hit counts | `0017246`, `9129070` | Decided 26 November |
| Target order (Shooter) | The same target could appear twice in a row | It never does; the other 5 are equally likely | `cc58402` | **Professor's approval still to be confirmed** |
| Aim line (Shooter) | The line could hit the player's own bullet and turn yellow | Bullets are on the `Ignore Raycast` layer | `d676319` | Tell the professor: the player sees something different |
| Login (all games) | Pressing Enter could log in 3 times | Logs in once, so one `SessionStart` line | `aa2d81f` | Older logs may show it 3 times |
| Keyboard and mouse (Shooter desktop rigs) | The rig installer unpaired them from the player input | They stay paired | `04e41fd` | One mouse round played, no problem reported |
| Voice instruction (Shooter desktop) | No voice instruction (the old text said "Left Mouse Click" and sat outside any canvas) | Voice rounds show `To Shoot: Say "Shoot"` in English or Spanish | `cb49805` | Tell the professor: the player sees something different. One voice round played on 28 November |
| Score, time and hint (Shooter desktop) | Tilted text floating over the scenery | Fixed on screen: score top-left and time top-right on dark panels, hint at the bottom | `857523c` | Tell the professor: the player sees them in different places. Checked in mouse rounds; hint position also checked for the voice version. VR unchanged |
| Extra effects switch (Shooter desktop) | No extra effects | `Extra Effects` checkbox on the rig installer, **off by default**. When on, both logs contain `Extra effects: ON`, and the desktop gun shows a muzzle flash and plays a short gunshot sound (CC0, see `GunShot_credits.txt`) on each shot, with a short trail behind each bullet. A hit plays a break sound and a timed-out target a soft puff, which starts as the next target appears (both made by code, see `TargetSounds_credits.txt`). At the old target position, a hit also bursts red pieces and a timed-out target drops grey pieces, for up to 0.65 s while the next target is already showing. A quiet wind loop plays through the round (2D, volume 0.15, made by code, see `WindLoop_credits.txt`). The desktop camera gets warm post-processing (`WarmSunny` profile: temperature 15, contrast 10, saturation 10, bloom threshold 1 and intensity 0.5), and the muzzle flash glows. The distance haze that this switch used to turn on is now part of the scene (see the Haze row) | `a7db0ab` to `938524d`, `bffae79` | Do not mix rounds with it on with experiment data. Whether the effects draw the eyes away from the next target, or the trail helps players correct their aim, is **not measured**. In one V2 desktop round **at wind volume 0.05** the target sound was heard clearly (by ear). At the present 0.15, an estimate puts the V2 target sound about 3 dB **quieter** than the wind at the farthest target; **not retested**. The colour changes alter how targets look; **not measured**. With it off, the logs are as before. **Check the box is unticked before experiments** |
| Bullet start point (Shooter desktop) | Slightly inside the gun muzzle | `SpawnDeBalas` is about 5 cm further forward, so bullets and the aim line start there. Applies to **all desktop rounds**, with the switch on or off | `609ba6a` | Tell the professor. Direction unchanged; effect on reaction times not measured. VR unchanged |
| Bullet colour (Shooter rigs) | Bright **pink**: the bullet used Unity's built-in material, which the render pipeline cannot draw. The old version has the same setting | **Brass gold** (`Bullet.mat`). Applies with the switch on or off, on desktop and VR, and wherever the shooter rigs are used (`PuzzleScene` refers to them) | `856d197` | Tell the professor: the bullet is less bright than before. Checked in an editor preview; no round played, VR and puzzle not tested |
| Town buildings (Shooter scene, all modes) | The five buildings were about 15 to 21 m tall, around 24 to 26 m from the player at their nearest edge | About **half the size** (8 to 10 m tall) and **closer**, about 18 to 20 m at the nearest edge, still beyond the farthest target (14.3 m). Applies to **every round**, with the extra effects switch on or off, on desktop and VR | `b3c5903`, `9766973` | Tell the professor: the background behind the targets is different, so older reaction times may not be comparable. Effect **not measured**. Checked in editor previews; no round played, VR not tested |
| Town scenery (Shooter props, all modes) | The `Environment` parent had scale 2: barrels about 1.7 m, large crates 2.2 m, fences 2 m and floating about 25 cm | `Environment` has scale 1. Barrels, crates, fences and the pack carts use their normal size (barrel about 0.85 m, fence 1 m) and the single ones rest on the ground; stacked groups keep their arrangement. Seven more fence pieces keep the fence lines the same length. Rocks and cacti are smaller, with varied sizes. `Cart_Art` unchanged. Applies to **every round**, on desktop and VR | `1e4c65e` | Tell the professor, as for the buildings. Effect **not measured**. Checked in editor previews; no round played, VR not tested |
| Ground (Shooter scene, all modes) | A stone path picture stretched once over the 100 m floor (very large stones), with a see-through material | **Soft grey stone ground** (first made warm brown, later changed to grey) (`ShooterGround.mat` with `ShooterGround.png`, made by code from the pack's stone texture; low contrast, not shiny, solid), stones later made about three times smaller (tiling 20 → 60). Floor widened from 100 m to 500 m so it reaches the horizon (`ShooterScene.unity`, object `Floor`, scale 10 → 50, 1, 50). Applies to **every round**, on desktop and VR | `3637683`, `0b1cb7d`, `6181678`, `bffae79` | Tell the professor: the ground and the background of some targets look different. Effect **not measured**. Checked in editor previews; no round played, VR not tested |
| Light (Shooter scene, all modes) | Four directional lights of strength 0.5 from different sides, surrounding light taken from the sky | **One warm sun** (strength 0.9, from high up, object `Directional Light`); the other three lights switched off, not deleted; surrounding light a single bright colour. No shadows yet. Applies to **every round**, on desktop and VR (`ShooterScene.unity`) | `0b1cb7d` | Tell the professor: the targets look different. Measured red brightness of the six targets in editor previews: **before 155 to 203, after 179 to 207** (more even between directions). Effect on reaction time **not measured**; no round played, VR not tested |
| Building size (Shooter scene, all modes) | Five buildings at the pack's own size (about 8 to 10 m tall); on screen they looked small, like a toy town | **Buildings 1.6 times larger** (about 12 to 17 m tall), moved outward so their nearest edge stays at least 20 m from the player (`ShooterScene.unity`, `Environment/Building1` to `Building5`). Fences and props unchanged. Applies to **every round**, on desktop and VR | `6181678` | Tell the professor: buildings cover more of the view, including part of the background near some targets. Effect on reaction time **not measured**. Checked in editor previews; no round played, VR not tested |
| Mountains and props (Shooter scene, all modes) | Flat ground up to an empty horizon, with few objects | **Two rings of low-poly mountains** about 125 m and 190 m away (made by code, see `Mountains_credits.txt`) and **133 props from the asset pack**: 23 beside the buildings, 110 cacti, rocks and grass beyond the fence, none closer than 17 m after the size change below (farthest target about 14 m). No colliders, so shots and the aim line behave as before (`ShooterScene.unity`, objects `Environment/Mountains` and `Environment/Props`). Applies to **every round**, on desktop and VR | `bffae79` | **Tell the professor: targets stand out less from their background.** Colour difference between each target and its immediate surroundings, measured in editor previews (haze off): average **189 before, 139 after (about 26% lower)**, lower in every direction. With the grey ground and haze added afterwards: **170** (about 10% lower than 189). Effect on reaction time and on performance **not measured**; do not mix rounds from before and after. Looked at in desktop play; VR not tested |
| Prop size (Shooter scene, all modes) | Barrels, boxes, crates, carts, rails and fences about real-life size next to buildings 1.6 times larger, so they looked tiny | **Barrels, boxes, crates, carts and hitching rails 1.6 times larger, fence 1.4 times taller** (51 objects in `Environment` and `Environment/Props/By the buildings`; stacked groups scaled together; one cart moved clear of a building). `Cart_Art`, cacti, rocks and grass unchanged. Applies to **every round**, on desktop and VR | `bffae79` | Tell the professor: the scenery around the targets looks different. Effect on reaction time **not measured**. Desktop play looked at; VR not tested |
| Haze (Shooter scene, all modes) | No haze (only with `Extra Effects` on) | **Pale grey-blue distance haze, always on**: linear fog from 35 to 240 m, saved in the scene, so mountains fade into the distance. Targets (up to about 14 m) are closer than the haze. The line that switched haze on with `Extra Effects` was removed (`SceneRigInstaller_Shooter.cs`, method `ApplyExtraEffects`; `ShooterScene.unity`, lighting settings). Applies to **every round**, on desktop and VR | `bffae79` | Tell the professor: the background of the targets changed. Target-to-surroundings colour difference in editor previews, with the grey ground: **151 without haze, 170 with it** (before the mountains: 189). Effect on reaction time and performance **not measured**; looked at in desktop play; VR not tested |
| Fence (Shooter scene, all modes) | Fence on three sides only, with large gaps (14 pieces) | **One closed rectangle** around all buildings and carts (34 pieces of the same asset pack fence, `Environment/Fence` objects). The east side moved from about 20 m to about 27 m from the player; six plants moved off the fence line. No colliders. Applies to **every round**, on desktop and VR | `bffae79` | Tell the professor: the scenery behind the targets changed. Target colour difference in editor previews was unchanged (170). Effect on reaction time **not measured**; looked at in desktop play, VR not tested |
| Target picture (Shooter) | Plain red square only | **Two more looks available:** red and white rings (`TargetRings.mat`) and a black human figure on a pale board (`TargetHuman.mat`), both drawn by code (see their `_credits.txt` files). The **plain red square stays the default**. Swap on `Prefabs/ObjetivoRea.prefab`, Mesh Renderer, Materials, Element 0 (`Target`, `TargetRings` or `TargetHuman`); all targets follow. The prefab now uses `TargetBoard.asset`, a copy of the cube with the picture upright on both faces. Size, hit area and scoring unchanged | `0bcd7cf` | With the default, targets look as before. **The logs do not record which look was used: check Element 0 is `Target` before experiments.** Ask the professor before using the figure with participants (ethics approval, aiming behaviour). Rough colour difference from the surroundings in previews: red square 162, figure 125 (rings measured about a quarter lower than the square in an earlier preview); reaction time **not measured**; looked at in desktop play, VR not tested |
| Shadows (Shooter scene, all modes) | No shadows (`Directional Light` Shadow Type was No Shadows, strength 0.21) | **Soft shadows from the sun**, strength 0.7, same sun angle. Drawn up to **60 m** while the shooter scene runs, then the shared 10 m value is restored (`Scripts/SceneShadowDistance.cs` on `Directional Light`; `ShooterScene.unity`). The look is subtle. Applies to **every round**, on desktop and VR | `42c66a4` | Tell the professor: the ground around and behind the targets changed, and each target casts a faint shadow that disappears with it. Red target brightness in editor previews unchanged (within 1 of 255). Effect on reaction time and performance **not measured**; checked in previews and a short editor Play check, VR not tested |
| Desktop gun aim (Shooter scene) | Gun, laser and bullets stayed level: they followed the mouse left and right only. Held far right at about eye height, pointing about 9° right of the view | **The gun follows the view up and down too, and is held lower right as in most shooters, pointing towards the screen centre**: `Revolver_LP_Normal` is now a child of `Camera` (position 0.32, -0.62, 0.75; rotation -0.68, -1.63, 0) and its 11 model parts were turned to line up with the bullet direction (`Desktop Rig - ShooterScene.prefab`). The laser crosses the screen centre 12 m away. No code change. Desktop rounds only; the VR rig is unchanged | `db5f1df` | **Do not mix desktop reaction times with earlier data**: players can now aim up and down as well, and the aim line starts from a different place. Ask the professor whether the level gun was intentional. Effect on reaction time **not measured** |
| Extra shot effects (Shooter VR) | The `Extra Effects` switch gave VR rounds only the hit, miss and wind effects | The VR guns also get the muzzle flash, gunshot sound and bullet trail: `ShotEffects` on each of the four right controllers, one `AudioSource` on the rig, and the installer now searches the rig's child objects (`ApplyExtraEffects`, `XR Origin (XR Rig) - ShooterScene.prefab`). **Off by default.** No post-processing in VR | `55845f9` | Do not mix rounds with it on with experiment data. Checked in editor Play runs with the XR Interaction Simulator; **not tested in a headset** (flash brightness, sound, performance) |
| Score and time (Shooter VR) | Small white text over the scenery (font size 12) | **Larger text (16) on dark panels**, centred where the text was, still moving with the head (`XR Origin (XR Rig) - ShooterScene.prefab`, `Timer_Panel` and `Score_Panel`). Applies to **every VR round** | `55845f9` | Tell the professor: the panels cover more of the view than the text did. Effect on reaction time **not measured**. Checked in editor previews with the simulator; **not tested in a headset** |
| One target set (Shooter scene, all modes) | Four copies of the same six targets (`V1_Basic_Version` to `V4_Eye_Control`); `ActivateObjectOnStart` switched on the chosen copy. The spatial sound copy had the sound sources | **One set, `Targets`**. `SpatialSoundSetup` switches the sounds on only in the spatial sound round. The version is read in one place (`SelectedShooterVersion`, `ShooterVersions.FromMenuName`) and also picks the desktop voice gun. `StartupController` removed from the scene. **If the scene is opened with no menu choice, the basic version now runs** (before, no targets appeared) | `3443ccf` | Target positions, sizes and look unchanged. Checked in short editor Play runs: basic, spatial sound and voice, desktop and VR without a headset (targets, sounds and gun correct). Eye control not tested. No round played by hand |
| One VR controller (Shooter VR rig) | Four copies of the same right controller (`V1_Basic_Version_Controller` to `V4_Eye_Control_Controller`), one per version, and an unused left controller. The installer switched on the copy named by the menu | **One `Right Controller` holding both guns** (74 objects to 24). The installer finds the guns on the rig or its children and switches on one, as on desktop. The controller selection code is removed | `b1ed430` | Checked in short editor Play runs: basic, spatial sound and voice, VR without a headset (one gun active, bullet leaves the muzzle, voice listening in the voice round, shot effects work when switched on) and desktop gun choice. Basic, voice and spatial sound rounds also played in the XR Interaction Simulator (voice and spatial with Extra Effects on). Eye control not tested. No headset |
| Shooting hint (Shooter VR) | VR showed no on-screen instruction; desktop did | **A hint below the score and time for the whole round**: "To Shoot: Press the Trigger Button" (basic and spatial sound) or "To Shoot: Say Shoot" (voice), in English and Spanish. New canvas `CanvasHint` on the VR rig; new text entry in `Shooting_Hint_Info` | `9753c24` | Changes what VR participants see, so tell the professor before comparing with earlier VR data. Checked in short editor Play runs without a headset (right hint in all three versions); both languages previewed for the trigger hint. Position not checked in a headset |
| Score, time and hint position (Shooter VR) | The panels were attached to the camera, so they **followed the head** | **Fixed in the world** as one board about 6 m ahead of the start position, bottom edge about 3.1 m high (above the targets), 1.6 times the previous canvas size. They no longer move when the player looks around, so they are out of view when facing away | `fb89c2e` | Changes what VR participants see, so tell the professor before comparing with earlier VR data. Checked in a short editor Play run with a simulated eye height; by calculation the board stays above all targets for eye heights up to 3.0 m. Also viewed in the XR Interaction Simulator. The trigger hint was reworded here from "Pull the Trigger" to "Press the Trigger Button". Not checked in a headset |
| Gun muzzle point (Shooter VR) | Bullets started at local position (0, 0.068, 0.129) on the revolver | Moved by hand to (0.0009, 0.0694, 0.1718), about **4 cm further forward**; bullets, the aim line and the muzzle flash start there | `5a2068d` | Small change to the VR experiment. Not checked in a headset |
| Keyboard and mouse at login (all games) | After VR was chosen on the mode screen, they stayed switched off in later Play sessions (seen in the editor) | The start menu **switches them on when it opens** (`LoginScreen.Awake`). Choosing VR still switches them off | `b1b32ae` | Nothing changes during a round |
| Enter key at login (all games) | Enter logged in from anywhere on the start menu, even with nothing selected | Enter logs in only when the ID field or the Save button is selected (the field is selected when the menu opens). Numpad Enter still works in the field and on the button | `be81c99` | Only matters if someone clicks the empty background first. Checked in Play mode with simulated input; no headset |
| Keyboard keys in menus (start menu and `RoomScene`) | Tab moved through the buttons of each menu separately and got stuck when two menus were open; Enter, Space and numpad Enter pressed a button 2 or 3 times; Tab still worked in VR mode, where the keyboard is switched off (an `OnGUI` copy read it) | Tab goes through **all visible buttons** top to bottom; Enter, Space and numpad Enter press once. **In VR mode (keyboard off) none of these keys work any more** | `1e21e6e` | Nothing changes during a round. Checked with simulated input in Desktop mode; no headset |

The first two Shooter changes are described in more detail in
[shooter-behaviour-contract.md](shooter-behaviour-contract.md).

## 2. Bugs fixed

### Shooter

| What was wrong | Fix | Where | Commit |
|---|---|---|---|
| The voice version depended on which script started first | The installer reads the version chosen in the menu, and the target manager starts later | `SceneRigInstaller_Shooter.ChooseRigPrefab`, `[DefaultExecutionOrder(100)]` on `ObjetivosManager` | `6c895f9` |
| The voice recogniser was never stopped | It is stopped and disposed with the gun | `ReconocimientoVoz.OnDestroy` | `c5666a0` |

### Menu, room and network

| What was wrong | Fix | Where | Commit |
|---|---|---|---|
| Login: the ID could be typed and Tab reached Save, but Enter did nothing. A VR run had left the keyboard switched off; typing and Tab still worked because they read it another way. Reproduced with simulated key presses in Unity 6; not proven to be the cause on Unity 2022.3 | The start menu switches the keyboard and mouse on | `LoginScreen.Awake` | `b1b32ae` |
| Start menu: the invisible text box of the keyboard hint covered the whole Save button, so Unity's normal mouse click never reached it | `Raycast Target` switched off on the hint text | `0-StartMenu.unity`, `DesktopHintText (TMP)` | `4b58c2e` |
| Menus: one Enter on a selected button counted 3 clicks in `RoomScene` (two `UIKeyboardNavigator` copies and the XR input module), Space and numpad Enter 2, and Tab stayed on `VRButton` instead of reaching the open portal menu. This probably caused the Shooter scene loading 3 times from one choice. Measured with simulated input in Desktop mode, no headset | One `MenuKeyboardNavigation` per scene replaces all six old navigators (see section 3). Now Enter, Space and numpad Enter count 1 click and Tab visits every visible button | `MenuKeyboardNavigation.cs`, `0-StartMenu.unity`, `RoomScene.unity` | `1e21e6e` |
| Choosing a mode threw an error after asking for a rig | Removed the code that could no longer run | `SceneRigInstaller.cs` | `c698964` |
| Asking for a rig twice left two rigs | The old rig is removed first (tested on the host only) | `NetworkRigSpawner.cs` | `15ce8a6` |
| A prefab without `NetworkObject` caused a warning on every play | Removed it from the network prefab list | default network prefab list | `e4c0b68` |

### Other games and shared code

| What was wrong | Fix | Where | Commit |
|---|---|---|---|
| An old pickup script threw an error every frame (Puzzle, GameOver desktop rigs) | Removed it; each rig already had a working grabber | `PickUpScript_DesktopMode` | `c6d1d7a` |
| Two audio listeners warned every frame (Puzzle, GameOver desktop rigs) | Removed the extra one | `CrossAimCamera` in 3 rig prefabs | `b2dd334` |
| The obstacle logger wrote to a folder before its file existed | It writes only after the file is created | `ObstacleCourseLogger.cs` | `733ed66` |
| The database logger said "connected" without checking | It pings the server and reports an error if events will not be saved | `LoggerService.Init`, `IsConnected` | `9580cb2` |

## 3. Cleanup and structure

None of these were meant to change what the player does or what is logged.

### Shooter

| Area | Change |
|---|---|
| Spawning | Timing and target choice moved to `TargetSpawner`, plain C# |
| Logging | Moved to `ShooterLogger` and `LogFile`; the log format was compared with recordings of the old code |
| Timer | `RoundTimer` counts, `Countdown` ends the round, `TimerDisplay` shows the time |
| Score and labels | `ScoreDisplay` and `TimerDisplay` share the `LocalizedDisplay` base class |
| Guns | Mouse and voice guns share the `Gun` base class; each gun owns a `BulletPool` (replaces the `PoolManager` singleton). The Parkour rig has no bullet assigned, so its gun does not fire |
| Hit detection | The `Disparable` tag was replaced by `IShootable` and the `Target` component |
| Rig installer | Unused code removed from `SceneRigInstaller_Shooter` (145 lines before, 94 now) |
| Desktop rig | One rig now serves mouse and voice rounds: the installer switches on the right gun (`SelectGun`). The separate voice rig was removed (`2803c32` to `e89e470`) |
| Names | Several Spanish and unclear fields renamed. `FormerlySerializedAs` keeps saved Inspector values: **do not remove it** |
| Tests | 31 EditMode tests in `Assets/Games/Shooter/Tests`, all passing on 28 November |
| Folders | The shooting game's own files moved to `Assets/Games/Shooter`; most scripts are grouped into `Gameplay`, `UI` and `Logic` |
| Removed | Unused scripts, objects, components and assets, including the spawn sound script (the sound now relies on `Play On Awake`) and `DesktopInteract` on the desktop Shooter rig |
| Extra effects | `ShotEffects`, `ScreenEffects` and `TargetEffects` share the `ExtraEffect` base class. The rig installer switches every `ExtraEffect` on the rig instead of naming each one (`ApplyExtraEffects`). Checked in a Play run with the switch off and on |
| Layout tidy-up | Consistent field order and blank lines in the shooter scripts, unused `using` lines removed from three test files, one comment typo fixed. No code logic changed |
| Readability | Clearer local names in the rig installer (`spawnPosition`, `spawnRotation`, `controller`), the timer text built from named `minutes` and `seconds`, and the trigger value named `FullyPressed`. Same behaviour |
| Unused lights | Removed three switched-off lights, `Directional Light (1)` to `(3)`, from `ShooterScene`. Nothing referred to them |

### Menu and login

| Change | Commit |
|---|---|
| Removed `SimpleButtonClick`, a second mouse click handler on the Save button; Unity's `Button` already does this. Unity also rewrote old settings in `0-StartMenu.unity` in its Unity 6 format. Checked with simulated input: one mouse click on Save reached the button once; no round played, no headset | `4b58c2e` |
| Rebuilt the start menu layout with the same look: every object under the canvas now has scale 1 and is sized by width, height and font size. The 3D box and the sprite became UI images (`HintStrip`, `LoginPanel`), the hint became one object (`Hint`), a second `Graphic Raycaster` was removed, the position and margin offsets that cancelled each other were removed, and objects were renamed (`Title`, `ParticipantIdField`). Compared in editor renders: at 1920x1080 about 0.1% of pixels differ slightly, along text edges; at 1280x720 the panel is also 1 to 2 pixels larger. Mouse, Tab and Enter checked with simulated input; no headset | `ab92001` |
| The start menu now **scales with the screen** (`Canvas Scaler`: Scale With Screen Size, reference 1920x1080, match 0.5); before it kept the same pixel size on every screen. In editor renders it is pixel-identical at 1920x1080 and keeps the same share of the width (34.8%) at 1280x720 and 3840x2160; 40% at 1024x768, 30% at 2560x1080. A later Play run with simulated input confirmed mouse, Tab and Enter still work | `ab92001` |
| Removed `LoginUIController`, an older second login script on the start menu canvas. Its `Save` method was not used; showing the cursor and focusing the ID field are also done by `LoginScreen`. Checked in Play mode with simulated input: the field has focus without a click, typing and Tab work, one mouse click presses Save once (Enter still presses it twice); no headset | `1ace851` |
| Removed two methods from `LoginScreen`: `IsPointerOverButton` (never called) and `DisableBackgroundRaycasts` with its call (it only changed `RawImage` objects, and the start menu has none). Compiles without errors; no Play run | `dd577a4` |
| Removed `OnGUI` from `LoginScreen`, an extra mouse click handler for the ID field and Save button; Unity's input field and `Button` already handle these clicks. Checked in Play mode with simulated input: a click focuses the ID field and typing works, one click on Save presses it once; no headset | `710a810` |
| Removed `ResetInputSystem` from `LoginScreen`. It reset every input device except the keyboard and mouse, which the login screen needs. Checked in Play mode with simulated input after switching the keyboard and mouse off beforehand (as a VR run leaves them): both are on at the menu, the field has focus, typing, Tab and a mouse click work; no headset | `710a810` |
| Removed `FixEventSystem` from `LoginScreen`. It destroyed extra EventSystems (the start menu has one) and switched the EventSystem and input module off and on right after Unity created them. Checked in Play mode with simulated input, with the keyboard and mouse switched off beforehand and again on a second Play: one EventSystem, the field has focus without a click, typing, Tab and mouse clicks work; no headset | `710a810` |
| Replaced `FocusInputFieldDelayed` in `LoginScreen` (a 0.15 s wait and a switch off and on of the ID field, 29 lines) with one call, `idInput.ActivateInputField()`, in `Start`. Removed its two fields, `autoFocusInputOnStart` and `hasAutoFocused` (nothing loads the start menu a second time). Checked in Play mode with simulated input, with the keyboard and mouse switched off beforehand and again on a second Play: the field has focus without a click and typing, Tab and mouse clicks work; no headset | `710a810` |
| Cut the Enter handling in `LoginScreen` from three paths to Unity's own: removed the `onEndEdit` listener and the `Update` method, and one `RemoveAllListeners` on the field. One Enter in the ID field used to call the login 3 times (`onSubmit`, `onEndEdit`, `Update`), and 3 times on the Save button (Unity, `Update`, `UIKeyboardNavigator`); only the `hasLoggedIn` guard stopped repeats. Counted with simulated input and an empty ID: now once in the field (also numpad Enter), twice on the button (Unity and `UIKeyboardNavigator`, which is shared with the room menus and not changed yet), and not at all with nothing selected (see section 1); no headset | `be81c99` |
| Replaced `UIKeyboardNavigator` (237 lines, six copies: one on the start menu canvas, five in `RoomScene`) with `MenuKeyboardNavigation` (about 50 lines, one copy on each scene's `EventSystem` object). It adds only what Unity's UI does not do: Tab and Shift+Tab move through the visible buttons top to bottom, and Space and numpad Enter press the selected button with a submit event; Enter is left to Unity, and Space is typed normally in the ID field. Checked with simulated input: start menu and a portal menu with the mode menu open give the Tab order and one click per key (before 2 or 3); no headset. `RoomScene.unity` was also re-saved in the Unity 6 format (the diff has many unrelated lines: layer masks, text wrapping, light and network defaults) | `1e21e6e`, `74a47a1` |
| Removed `StartMenuInputFixer` (the script and its empty object in `0-StartMenu.unity`). It unlocked the cursor (`LoginScreen` does this too), destroyed extra EventSystems (the scene has one), switched the input module off and on, and had a focus option that was already switched off. Checked in Play mode with simulated input, with the keyboard and mouse switched off and the cursor locked and hidden beforehand, and again on a second Play: both on, cursor visible, field focused, typing, Tab, Enter and mouse clicks work; no headset | `e5c77bb` |
| Reduced the Save button and ID field setup in `LoginScreen.Start` to two `AddListener` calls, one for each, and dropped their null checks and log lines. `RemoveAllListeners` never removed anything (no other code adds listeners; it never touches the Inspector's list), `interactable = true` was already set in the scene, and the null check only hid the same error. Checked in Play mode with simulated input and an empty ID (so nothing is saved): Enter in the ID field, Enter on Save and a mouse click on Save each call the login once; no headset | `ec8b305` |

### Whole project

| Change | Commits |
|---|---|
| Removed 33 unused scripts and the folders left empty | `f8f9d46` to `1772261` |
| Replaced deprecated calls in the network rig spawner | `67321f8` |
| Included the VR Simulator package in `Packages` and fixed its Unity 6 compile error | `f522828`, `0e78da2` |

## 4. Open problems

### Questions for the professor

| Question | Detail |
|---|---|
| Is the no-repeat target rule approved? | See section 1 |
| Are two very fast stored reaction times valid? | 2 of 345 are under 0.5 s: 0.290 s (`reaction-time-20251218-105947.txt`) and 0.102 s (`reaction-time-20251219-132834.txt`) |
| How should older logs with repeated `SessionStart` be read? | Of 202 stored session logs, 57 show it 3 times and 1 shows it twice |
| Should the Game Over score be visible? | `Score_text` is hidden because its parent `BaseCanva` is switched off |
| Should a session stop if the database is unreachable? | Now it warns and continues, and events are not saved |
| May the pistol's trigger handling change? | It fires only when the input value is exactly 1; changing this could change when a VR trigger fires |
| Is it acceptable that Shooter targets are easier to see in some directions? | The background behind a target differs by direction (seen in editor screenshots; effect on reaction times not measured). May the scenery or targets be changed? |

### Known problems, not fixed

| Problem | Detail |
|---|---|
| The login error message is never shown | `ErrorText` is switched off in `0-StartMenu.unity` and the code only sets its text. When switched on in the editor it is mostly hidden behind the ID field |
| `DesktopLongDistanceGrabber.OnInteract` not found | Error on the Game Over screen |
| "Coroutine couldn't be started ... DesktopButton is inactive" | Error in the menu; no effect seen |
| "The referenced script is missing" warnings during play | Source not yet found; none in the prefabs and scenes that use the Shooter scripts |
| The saved mode is not applied in RoomScene | The person has to choose the mode again |
| Voice shooting may fire without the word being said | Suspected, not proven; the recogniser uses `ConfidenceLevel.Low` |
| Some logs are written inside `Assets/` | Test rounds add files to the project |

### Expected messages without a headset

- `No OpenXR loader library found` and `Failed to initialize XR Loader`
- `[RigInstall] Could not find controller` on desktop rigs

## 5. Not tested

- VR mode in a headset, in every game. With the simulator, only the Shooter basic, spatial sound and voice variants have been played
- The eye control variant (`V4_Eye_Control`)
- A remote (non-host) network client
- The gun on the Parkour rig
- Voice response delay, which is included in voice reaction times and has not been measured

## Keeping this file up to date

Add an entry with every fix. A change that affects behaviour or data goes in section 1.

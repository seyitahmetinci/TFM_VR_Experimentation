# Puzzle scene: behaviour contract and golden master

Written before refactoring the Puzzle scene (`Assets/Scenes/PuzzleScene.unity`, **since 6 December in `Assets/Games/Puzzle/Scenes/`, and since 24 December in `Assets/Scenes/Puzzle/`**; scripts in `Assets/Scripts/Puzzle/`
plus `Assets/DesktopLongDistanceGrabber.cs` and `Assets/VRRayPuzzleButtonClick.cs`; **since 6 December all of them are in `Assets/Games/Puzzle/Scripts/`, since 24 December in `Assets/Scenes/Puzzle/Scripts/`** (`DesktopLongDistanceGrabber` is now in `Assets/Shared/Scripts/Player/`, because other scenes use it), in the folders `Gameplay`, `Desktop`, `VR`, `Effects`, `UI` and `Logic`). The refactor must change the
structure of the code without changing what the game does or what it writes to the log, so that data from past and
future experiments stays comparable. The text of the Puzzle log is **frozen** for now, like the Shooter log (a script
outside this repository may read it).

Code references are to the code as it was on 4 December 2026, before any change to the Puzzle scene.

Sections 6 to 8 describe the game as it is since 5 and 6 December 2026 (Desktop and VR interaction, feedback, the room, the hint card and the sound); the room and screen text changed on 6 December and are in rows F8 to F10.

Section 6 describes the Desktop interaction as it is since 5 December 2026 (a preview of where the hat will go, and the
hat flying to the hand and gliding to the stand), and section 7 the VR interaction (the same preview and the same
placement rules, grabbing with the grip, a hat that falls goes back). The rules of sections 2 and 4 describe the code as
it was; where a rule has changed it says so.

For every change made since the Unity 6 upgrade, see [changes.md](changes.md). The Shooter equivalent of this file is
[shooter-behaviour-contract.md](shooter-behaviour-contract.md).

## 1. The game in short

Six hats lie on pedestals and five stands (`Stand_bob`, `_carla`, `_diego`, `_alice`, `_enma`) wait on a table. The
`Sombrero` hat has no stand. The player picks up one hat at a time; a clue panel for that hat appears. The player
puts it on the stand it belongs to, then presses the check button. When all five stands hold the right hat, the game
ends and the Game Over scene shows time and accuracy.

Variants, chosen by the menu (`ObjectToActivate`, read by `ActivateObjectOnStart`):

| Variant | `ObjectToActivate` | Desktop rig | Pickup range | VR |
|---|---|---|---|---|
| Short distance | `V1_Corta_Distancia` | `Desktop Rig - Puzzle Game` with `DesktopGrabber` | 1.7 m | VR rig in the scene, toolkit grabbing |
| Long distance | `V2_Larga_Distancia` | `Desktop Rig - Puzzle Game - Long Distance` with `DesktopLongDistanceGrabber` | 40 m | VR rig, ray (`PlaceHatWithRaycast` was removed, section 7) |

## 2. Behaviour contract

Rules marked **[run]** were observed in the Desktop runs of section 4. The others are read from the code only.

| # | Rule | Where |
|---|---|---|
| 1 | At scene start `PuzzleLogsManager` opens `Assets/Logs/3-PuzzleSceneLogs/puzzle-game4-log.txt` (name and folder are set in the scene). If the file exists, it appends `--- NUEVA SESION ---` and the date; if not, it writes a header. Then it writes `=== INICIO DEL PUZZLE ===`, the start time, `Objetivo: Colocar 5 sombreros en sus stands correctos` and a blank line. **[run]** | `PuzzleLogsManager.Start`, `CreateLogFile`, `StartGame` |
| 2 | The rig is chosen after one frame: VR uses the rig already in the scene; Desktop with `V2_Larga_Distancia` active uses the long-distance Desktop rig; any other Desktop case uses the short one. **[run]** | `SceneRigInstaller_Puzzle` |
| 3 | Picking up a hat logs `AGARRE - Sombrero '<name>' agarrado` and, if the hat has a clue, `PISTA - ...`. All clue panels are hidden and only that hat's panel is shown. **[run]** | `ShowClueOnGrab.HandleGrab`, the two Desktop grabbers |
| 4 | The first pickup time of each hat is remembered once and never replaced. | `PuzzleLogsManager.RegistrarAgarreSombrero` |
| 5 | Letting go logs `SUELTA - Sombrero '<name>' soltado` and hides the clue panel. **[run]** | `ShowClueOnGrab.HandleRelease` |
| 6 | A hat that is placed on a stand is moved to the stand's snap point (turned to yaw 180 degrees), held still for 0.15 s and then frozen. On Desktop the grabber lets go of it. **[run]** Since 5 December a stand never takes a hat by touching its zone (the trigger code was removed): on Desktop a hat is placed only by pressing the key (section 6), in VR only by letting go of it (section 7). A hat that falls into a zone by itself stays where it lands and is not scored (see 3.K). | `HatStandTrigger.ForcePlaceHat`, `SnapAndSettle` |
| 7 | If the hat's name (without `(Clone)`) is the stand's `correctHatName`, the log gets `ACIERTO - Sombrero '<hat>' colocado correctamente en stand '<stand>'`, then the lines `    Progreso: N/5 sombreros correctos`, `    Intentos para este sombrero: K`, `    Tiempo desde primer agarre: X.XXs`, and a blank line. **[run]** | `RegistrarColocacionCorrecta` |
| 8 | Otherwise (only when the hat enters, not while it stays) the log gets `ERROR - Sombrero '<hat>' colocado incorrectamente en stand '<stand>'`, `    Intentos para este sombrero: K`, and a blank line. **[run]** | `RegistrarColocacionIncorrecta` |
| 9 | A stand holds one hat. Another hat is refused while the first is within 0.20 m of the snap point. Since 5 December there is no cooldown after a hat leaves (it was 0.9 s and only served the trigger code), so a hat can be taken off a stand and put back at once. | `HatStandTrigger.IsOccupiedByAnother`, `ForcePlaceHat` |
| 10 | When the correct hat on a stand is taken off, the log gets `REMOCION - Sombrero '<hat>' removido del stand '<stand>'`, `    Progreso: N/5 ...` (one less, never below 0) and a blank line. A wrong hat leaving logs nothing. **[run]** Since 5 December the stand is told when the hat is picked up (Desktop and VR), so the `REMOCION` is written at that moment (sections 6 and 7), not when the hat is 0.20 m away. A hat that is sent home by the button leaves its stand free once it is more than 0.20 m from the snap point. | `RemoveHatIfOnStand`, `RegistrarRemoverSombrero` |
| 11 | The same event for the same hat (and stand) within 0.5 s is not logged twice. This applies to every line type above. | `PuzzleLogsManager` cooldown |
| 12 | The check button is pressed on Desktop with a click or `E` (a ray of 4 m from the camera), in VR by touching it (short) or with the trigger on a ray (long). It has a 0.5 s cooldown and flashes green for 0.3 s. **[run]** (Desktop) | `DesktopButtonInteractor`, `CheckHatsOnTouch`, `VRRayPuzzleButtonClick` |
| 13 | A press counts the correct hats by physics: a stand counts if its zone holds a collider tagged `Hat` named like the stand's `correctHatName`. The board shows `N/5`. **[run]** | `CheckHatsOnTouch.GetCorrectHatsCount` |
| 14 | If not all stands are correct, every hat that is not correctly placed goes back to its start position and rotation, with its speed set to zero. This happens twice, the second time after one physics step. **Nothing is written to the log for a failed check.** Correct hats stay. **[run]** Since 5 December the hats first stay on their stands for `wrongHatsReturnDelay` (1.5 s, a setting on the button) so the player sees each hat's verdict (a sound at each hat, see section 8), and presses of the button during that wait are ignored. A hat that lies on the floor also goes back by itself after 2 s, without the button (rule V9). **Since 6 December the wrong hats do not jump: after the wait they glide back in `wrongHatsGlideSeconds` (0.6 s), with their physics and colliders off so nobody can grab them half way, and the presses are ignored until they have arrived (0 = the old jump). A hat somebody is holding at that moment still goes back at once.** | `ReturnWrongHats`, `HatGlideHome`, `ResetIncorrectHats`, `SecondPassReset` |
| 15 | If all stands are correct, the log gets the completion block (section 4), the time and accuracy are stored in `SceneTracker` (if it exists), and after 2 s `PreviousGame` is set to `Puzzle` and `GameOverScene` is loaded. **[run]** | `CheckAndUpdateHats`, `DelayAndLoadScene` |
| 16 | Accuracy = `aciertos / intentos * 100`. `intentos` counts every `ACIERTO` and every `ERROR` line; `aciertos` goes up with each `ACIERTO` and down with each `REMOCION`. The time is `Time.time` since the log manager started, not the chronometer on the board. **[run]** | `PuzzleLogsManager.ObtenerEstadisticas` |
| 17 | The Game Over scene shows `Time: mm:ss` and `Accuracy: X.X%` from `SceneTracker`. | `GameOverScreen` |
| 18 | Numbers in the log use the machine's culture. The logs of 28 November 2025 have commas (`[1,11s]`), those of 6 May 2026 and today have dots. | `ToString` / interpolation without culture |

## 3. Known behaviour, kept for now

None of these has been changed. Each is a candidate for a later, separate step, to be decided together.

| # | Observation | Evidence |
|---|---|---|
| A | **Fixed on 4 December (`5cffef6`).** Both Desktop grabbers threw a `NullReferenceException` whenever a hat was placed through a stand: `HatStandTrigger.ForcePlaceHat` makes the grabber let go, which sets its `held` to null, and the next line failed (`DesktopLongDistanceGrabber.cs:147`, `DesktopGrabber.cs:136`). The placement, the clue and the log worked anyway. Both grabbers now return after the stand takes the hat. | Seen in both variants before the fix (the short one once a stand was closer than the held hat). After the fix a replay of the long run has the same log shape (74 lines) and no exception. |
| B | **Fixed on 5 December (`26e266b`): both Desktop grabbers now aim with a ray that only sees the stand layer, so nothing in front of the camera can block it.** Before: **in the short Desktop variant the stand ray was usually blocked by the hat in the hand.** The held hat is 1.1 m in front of the camera, in the middle of the view, so a stand farther than 1.1 m is not found. The hat is then simply dropped and the stand accepts it when it falls into the zone. Both ways log the same lines. | Short run: a drop aimed at a stand 1.5 m away only dropped the hat on the floor. Seen in a scripted run, not with a person. |
| C | `Tiempo desde primer agarre` counts from the first pickup ever, also if that hat was dropped on the floor or sent back by the button. | Short run: 53.13 s and 124.69 s for hats picked up for 0.35 s. |
| D | A hat placed again after a `REMOCION` counts as another attempt, which lowers the accuracy: 5 correct and 1 wrong gave 71.4% (7 attempts) in the short run and 83.3% (6 attempts) in the long run, where nothing was removed. | Both runs. |
| E | The log has no participant ID, and every session is appended to one file (76 sessions, 31 completed, in the current file). Texts are Spanish. The `5` is written into the text. | `Assets/Logs/3-PuzzleSceneLogs/puzzle-game4-log.txt` |
| F | Three counts of "correct hats" exist: a static counter in `HatStandTrigger` that nothing reads, `aciertos` in the log manager, and the physics count in `CheckHatsOnTouch`, which alone decides the end of the game. | Code |
| G | In the stored logs, 3 of 57 `ERROR` lines come at the same instant as an `ACIERTO` for the same hat (a correct hat that also touches a neighbour's zone is a likely cause, not proven). | Stored log |
| H | **Cleaned up on 4 December (`71f1c7e`, `0f138eb`, `06f3656`).** The chronometer's stop, restart and final-time methods, `HatStandTrigger.SetHighlighted` and its fields, `PlaceHatWithRaycast.ForceStabilize` and the inactive copy of a stand (`Stand_enma_old`) were removed. Both open points were closed on 6 December: `SceneRigInstaller_Puzzle` has no `ForceInstallNow` (only the shared base class and the obstacle course installer have one), and the inactive second check button, `Reset_Button - BIG`, is the long-distance variant's button, not a leftover. | Search of the project; replay of the long-distance run |
| I | `Assets/puzzle-game4-log.txt` (5 MB, 123,750 lines, last written 25 November 2025) is tracked in git but nothing writes to it any more. | File |
| J | Running the Puzzle scene alone ends in a `NullReferenceException` in `GameOverScreen.Start`, because `SceneTracker` lives in the room. Not a problem in normal play. | Both runs |
| K | A hat that rests in the correct stand's zone without having been placed (dropped there on Desktop, or thrown there in VR) is counted by the check button (rule 13) but has no `ACIERTO` in the log, so a game can end with fewer `ACIERTO` lines than hats, and the accuracy is higher than the log's attempts say. Before 5 December the stand took such a hat on Desktop. A candidate for a later step: the button counts what the stands hold (`HoldsHat`) instead of what overlaps the zone. | Code (not seen in a run) |

## 4. Golden master (captured from the code as it was)

Method: the Puzzle scene was played in Desktop mode in the editor on 4 December 2026, once per variant. Keys were not
pressed. The game's own grabber methods (`TryPickup`, `TryDropOrPlace`) and the button interactor's `TryPressButton`
were called from a script, after moving the rig close to the hat or the stand, as a person walking would. Because
the runs are scripted and their times are long, compare **structure, counts and rules**, not times. The scene was
run on its own, so `SceneTracker` did not exist (rule 15 stored nothing). VR was not run.

Scenario of both runs: a correct placement, a wrong placement (`PoliceCap` on the `CowboyHat` stand), a check with
some hats right (the wrong one went home, the right ones stayed), the rest placed, a final check. The short run also
had a drop that missed every stand (hat on the floor, sent home by a check) and a `REMOCION`.

### 4.1 Run 1: Desktop, short distance (`V1_Corta_Distancia`)

```text
--- NUEVA SESION ---
Sesión iniciada el: 04-12-2026 12:17:49

=== INICIO DEL PUZZLE ===
Tiempo de inicio: 04-12-2026 12:17:49
Objetivo: Colocar 5 sombreros en sus stands correctos

[54.93s] AGARRE - Sombrero 'MagicianHat' agarrado
[54.93s] PISTA - Pista mostrada para sombrero 'MagicianHat'
[61.89s] SUELTA - Sombrero 'MagicianHat' soltado
[107.33s] AGARRE - Sombrero 'MagicianHat' agarrado
[107.33s] PISTA - Pista mostrada para sombrero 'MagicianHat'
[107.68s] SUELTA - Sombrero 'MagicianHat' soltado
[108.06s] ACIERTO - Sombrero 'MagicianHat' colocado correctamente en stand 'MagicianHat'
    Progreso: 1/5 sombreros correctos
    Intentos para este sombrero: 1
    Tiempo desde primer agarre: 53.13s

[120.88s] AGARRE - Sombrero 'PoliceCap' agarrado
[120.88s] PISTA - Pista mostrada para sombrero 'PoliceCap'
[121.23s] SUELTA - Sombrero 'PoliceCap' soltado
[121.60s] ERROR - Sombrero 'PoliceCap' colocado incorrectamente en stand 'CowboyHat'
    Intentos para este sombrero: 1

[140.28s] REMOCION - Sombrero 'MagicianHat' removido del stand 'MagicianHat'
    Progreso: 0/5 sombreros correctos
...
=== PUZZLE COMPLETADO ===
Todos los sombreros colocados correctamente!
Tiempo total: 189.98 segundos (3.2 minutos)
Estadisticas finales:
    - Total de intentos: 7
    - Aciertos: 5
    - Errores: 1
    - Precisión: 71.4%
    - Promedio de tiempo por acierto: 38.00s

Detalles por sombrero:
    - MagicianHat: 2 intentos
    - PoliceCap: 2 intentos
    - Crown: 1 intentos
    - VikingHelmet: 1 intentos
    - CowboyHat: 1 intentos

Juego completado el: 04-12-2026 12:21:21
=====================================
```

(`...` stands for the placements of `Crown`, `VikingHelmet`, `CowboyHat` and the final two, written like the first
`ACIERTO` with `Progreso: 1/5` up to `5/5`.) What the run showed:

- The check with one right and one wrong hat left the board at `1/5`, sent the wrong hat home and wrote nothing.
- A check with a hat on the floor sent it home, board `0/5`, nothing written.
- Lifting the right hat off its stand wrote the `REMOCION` and the board went back down.
- The last check with five right hats wrote the completion block, then the scene changed to Game Over after about 2 s.

### 4.2 Run 2: Desktop, long distance (`V2_Larga_Distancia`)

Same line shapes as run 1, with these differences:

- Every placement goes through the stand (`ForcePlaceHat`): `AGARRE`, `PISTA`, `SUELTA` and `ACIERTO` or `ERROR` are logged at the same instant, and each threw the exception of 3.A (fixed since).
- `Tiempo desde primer agarre` is `0.00s` for hats picked up and placed in the same call.
- `PlaceHatWithRaycast` was present and disabled on all six hats; the check button is the lower one (y 0.59).
- Completion: `Total de intentos: 6`, `Aciertos: 5`, `Errores: 1`, `Precisión: 83.3%`, `Tiempo total: 68.46 segundos`.

## 5. Not covered

- VR in a headset was only tried by the project owner during the changes of section 7, and was not run as a whole game. What was checked by script in Play mode (VR rig, short and long) is listed there; the log of a whole VR game was not compared with the golden master.
- The real keys and mouse in the runs of section 4: the grabbers' own methods were called, not the input actions. The Desktop feel of section 6 was played by the project owner (long variant); the short variant was checked by script only (the short rig swapped in for the long one in Play mode).
- A built player, and the menu path into the scene (the runs set `ObjectToActivate` directly).
- What the Game Over scene shows for the Puzzle (no `SceneTracker`).

Logic tests are added when the logic is extracted.

## 6. Desktop interaction since 5 December 2026

What changed is how the Desktop player carries and places a hat. The text of the log and rules 1 to 18 are unchanged:
a whole game in instant mode (fly and glide times set to 0) wrote the same 71 log lines as the run before the changes,
once the times were removed, in the long variant. VR changed later the same day, with the same rules (section 7). The code is `Assets/Scenes/Puzzle/Scripts/Desktop/DesktopHatGrabber.cs`
(shared), `DesktopLongDistanceGrabber.cs` (long: the crosshair colour; also on a GameOver rig), `DesktopGrabber.cs` (short: nothing of its
own) and `HatStandTrigger.cs`; the steps are in [changes.md](changes.md).

| # | Rule | Where |
|---|---|---|
| D1 | The same key does both: `E` or the left click picks up the hat aimed at, and the second press places or drops it. | `DesktopHatGrabber.HandleInteract` |
| D2 | The picked-up hat flies to the hold point in 0.15 s and is held in the centre of the view, upright and facing the player (the camera's left-right turn plus 180 degrees, no tilt). That is the turn a stand gives it, so it is not spun when placed. | `HatCarrier` (`BeginFlyToHand`, `FlyToHand`) |
| D3 | If the hat was on a stand, the stand is told at the moment of pickup: the `REMOCION` of rule 10 is written then, not when the hat is 0.20 m away. | `TryPickup`, `HatStandTrigger.RemoveHatIfOnStand` |
| D4 | The stand being aimed at is found with a ray from the camera that only sees the stand layer (`HatStand`): 50 m in the long variant, 3 m in the short one (settings on the grabber). Hitting a stand's invisible zone or its body counts as that stand. | `FindStandInFront`, `StandOf` |
| D5 | While a hat is held, the aimed stand shows a see-through copy of it (every part of the hat) at its snap point and with its turn, only if the stand is free. The copy is the same for every stand and every hat: it does not say whether the hat belongs there, the answer only comes after placing (rules 7 and 8). Only one stand shows it at a time. | `StandGhostHover`, `HatStandTrigger.ShowGhost` |
| D6 | The hat in the hand is hidden while a copy shows, and visible again when the player looks away, the stand is taken, or the hat is being placed. | `HatAimFeedback`, `HatVisibility` |
| D7 | Pressing the key with a free stand aimed at: the hat glides to the stand's snap point in 0.2 s, still in the hand, and then the stand takes it. `SUELTA` and `ACIERTO` or `ERROR` are written when it arrives, about 0.2 s after the press. A second press during the glide does nothing. | `TryDropOrPlace`, `HatCarrier.Glide`, `LetGo` |
| D8 | Pressing the key with no stand aimed at, or a stand that is taken: the hat is let go where it is and falls (no throw). It is not scored, even if it lands in a stand's zone (rule 6). | `LetGo` |
| D9 | A stand does not take a hat by touch, on Desktop or in VR: on Desktop only when the key is pressed, in VR only when the hat is let go (V6). | `HatStandTrigger.ForcePlaceHat` |
| D10 | The crosshair stays visible while holding. In the long variant it turns yellow when a stand is aimed at. | `DesktopLongDistanceGrabber` |
| D11 | Settings on the grabber (all rigs): `flyToHandSeconds` and `glideToStandSeconds` (0 = instant), `pickupRange`, `standMaxDistance`, `standLayerMask`. | `DesktopHatGrabber` |
| D12 | Since 6 December the short-distance Desktop player walks at 2.0 m/s and sprints at 3.5 m/s (it was 3.5 and 6.0, which felt too fast in the small room). The long-distance Desktop player does not walk (speed 0). Mouse sensitivity is 0.06 in both. Settings on `Desktop Rig - Puzzle Game.prefab`. **Walking time to a hat or the table is longer than in data recorded before 6 December.** | `DesktopFirstPersonController` (`walkSpeed`, `sprintSpeed`) |
| D13 | With the hands empty, the hat the camera is aimed at and could pick up (inside the pick-up range) gets brighter, with a soft pulse, so it is clear it can be taken. It goes back to normal when the player looks away or picks it up. Only the look changes: nothing is written to the log and no material asset is edited. | `HatAimHighlight`, `DesktopHatGrabber.FindHatInFront` |

## 7. VR interaction since 5 December 2026

VR now follows the same placement rules as Desktop (sections 2 and 6), so the log lines of rules 3 to 11 are written the
same way; only how the hat is held and let go differs. The old VR placement code (`PlaceHatWithRaycast`, `VRHatRaycastToggle`,
`VRRayStandHighlighter`, the magnetism and the highlight of the stand) was removed. The steps are in [changes.md](changes.md).
All of this was checked by script in Play mode on the VR rig (a fake controller and manual grabs); **the feel on a headset is
the project owner's to confirm**, and the thresholds marked below are choices to tune there.

Code in `Assets/Scenes/Puzzle/Scripts/`: `VR/VRHatPlacement.cs`, `VR/HandInputAnimator.cs`, `VR/HatAwareSnapTurnProvider.cs`, `Gameplay/FallenHatRecovery.cs`,
`Gameplay/HatStandTrigger.cs`; plain logic and tests in `Logic/` and `Tests/` (`FallenHatRule`, `HeldHatTurnRule`, `StandRules`, `StandOccupancy`, `CheckPressRule`, `CheckRules`).

| # | Rule | Where |
|---|---|---|
| V1 | A hat is grabbed with the **grip** button (not the index trigger), in short and long distance. | `Select` action of the rig's controllers |
| V2 | Short distance: the hand takes the hat by touch (direct interactor). Long distance: the ray takes it, the hat **stays where it is** (it does not jump to the hand), and the thumbstick up and down brings it nearer or further. Walking is off in the long variant, so the thumbstick is free for this. | `XRRayInteractor` (`useForceGrab` off, `manipulateAttachTransform` on), `DisableLocomotionForLongVR` |
| V3 | The long ray is always visible and thin (5 mm), white with a blue tint when it points at something it can use. The hands close with the grip and point with the trigger (both hands, the right one mirrored). Cosmetic only. | `XRInteractorLineVisual`, `HandInputAnimator` |
| V4 | While a hat is held the player only turns on a firm push of the thumbstick (at least 0.7) within 25 degrees of sideways, and never turns around; without a held hat the snap turn is the toolkit's. This keeps bringing the hat nearer or further from turning the player. **Thresholds to confirm on the headset.** | `HatAwareSnapTurnProvider`, `HeldHatTurnRule` |
| V5 | While a hat is held, the stand it would go on shows the see-through copy (rule D5) if the stand is free. Long distance: the stand the ray points at (a ray of 50 m that only sees the stand layer; the stand's zone or body counts). Short distance: the stand whose snap point is nearest to the hat, if within 0.35 m (it was 0.25 m until 6 December, raised because the stands are further from the table edge). Only one stand shows it at a time. | `VRHatPlacement.FindStand`, `StandGhostHover` |
| V6 | Letting go with a stand chosen as in V5: the copy goes, and one frame later, if the hat was not grabbed again and the stand is free, the stand takes the hat (rules 6 to 8: snap, `ACIERTO` or `ERROR`). With no stand, or a taken stand, the hat is let go and falls, with the speed the toolkit gives it (it can be thrown). A stand never takes a hat by touch in VR. | `VRHatPlacement.OnReleased`, `PlaceOnStand`, `HatStandTrigger.ForcePlaceHat` |
| V7 | Grabbing a hat tells every stand: the one holding it frees itself and writes the `REMOCION` of rule 10 at that moment. | `VRHatPlacement.OnGrabbed`, `RemoveHatIfOnStand` |
| V8 | **One hat at a time.** While any hand holds a hat, every other interactor of both hands (direct and ray) is locked, so a second hat cannot be picked up with either hand, until the hat is let go. This is the same as on Desktop, and it means the hint card always belongs to the hat in the hand. Until 6 December each hand could hold its own hat, and the short-distance rig had no lock at all. Both rigs have the lock on both hands. | `SingleHandHatMutex` (shared across hands) |
| V9 | **Both VR and Desktop.** A hat that nobody holds, that is not on a stand and that has been below 0.5 m (on the floor) for 2 s goes back to its start position and rotation, with its speed set to zero, as the button does for a loose hat. A hat in the hand (VR or Desktop) or on a stand is never sent back, however low. **Nothing is written to the log.** Settings on the `Stands` object: `lowestOkHeight`, `secondsBeforeReturn`. | `FallenHatRecovery`, `FallenHatRule` |
| V10 | The VR rig's collider is a thin capsule (radius 0.1 m, skin 0.08 m) so the body can get close to the stands and the table. | `CharacterController` of the rig |
| V11 | A hat that a hand or a ray is over (hovered) and that nobody holds yet gets brighter, with a soft pulse, the same as the Desktop aim highlight (D13). It goes back to normal when the hand moves away or grabs the hat. Only the look changes: nothing is written to the log. The component is on the six hats of `PuzzleScene` only, not on the hat prefabs. Checked with a headset on 6 December 2026: it looks good, and grabbing a single hat per hand still works (V8). | `VRHatHoverHighlight`, `HatAimHighlight` |

The stand's trigger code (`OnTriggerEnter`, `OnTriggerStay`, `OnTriggerExit`, the debounce and the cooldown) was removed on 5 December:
placing is always on purpose now, in VR and on Desktop. The zone is still a trigger collider, used to aim at the stand
(layer `HatStand`) and by the check button, which counts hats by overlapping it (rule 13), see 3.K.

## 8. Feedback since 5 December 2026 (sounds and particles)

Sounds and particles only; nothing here is written to the log and no rule of sections 2, 6 and 7 changes except the short wait of rule 14.
The player must **not** learn whether a hat is right when placing it: the verdict comes only from the check button.

| # | Rule | Where |
|---|---|---|
| F1 | Placing a hat on a stand plays the same knock for every hat, right or wrong. | `PuzzleFeedback.OnHatPlaced`, `HatStandTrigger.HatPlaced` |
| F2 | Pressing the check button plays a click, and then the verdict: for each hat that sits on a stand, a chime at the hat if it is on its own stand and a bonk if it is on another stand, and a rising arpeggio (all five right) or two falling notes (not all right) at the button. | `PuzzleFeedback`, `CheckHatsOnTouch.HatChecked`, `CheckPassed`, `CheckFailed` |
| F3 | At the same moment as the chime or the bonk of F2, a burst of green and gold sparkles rises at each hat that is on its own stand, and a puff of red smoke at each hat that is on another stand (prefabs `CorrectBurst` and `WrongPuff`, about 15 cm high, gone after 3 s). There is nothing of this at placement. | `PuzzleFeedback.OnHatChecked`, `Assets/Scenes/Puzzle/Effects/` |
| F4 | The sounds are in `Assets/Scenes/Puzzle/Audio/` (placeholders made by a script, replaceable by files with the same names). The volume is a setting on the `PuzzleFeedback` object. | `PuzzleFeedback` |
| F5 | The check button (both the small one of the short variant and the big one of the long variant) is a brass housing with a glossy red dome and a light ring. The dome glows softly while it waits and sinks 6 mm when pressed and springs back in 0.2 s. After a check the ring and the dome turn green when all hats are right (until the scene changes), and the ring blinks red for 1.5 s when they are not. It replaces the old green flash. | `CheckButtonVisuals`, `CheckHatsOnTouch.Pressed`, `CheckPassed`, `CheckFailed` |
| F6 | While the player aims at the check button (the Desktop crosshair or the VR ray) the dome swells by 12% and glows brighter and the ring pulses white, so it is clear the button can be pressed. It goes back to normal when the aim leaves. The aim area of the small button is larger than the button itself, so it is easy to hit. | `CheckButtonVisuals.SetHovered`, `DesktopButtonInteractor`, `VRRayPuzzleButtonClick` |
| F7 | The check button's feedback is spread out in time so that each sound can be heard: the press sound first, then the verdict of each hat one after the other (the first after 0.25 s, then every 0.15 s, each with its own sound and particles), and the overall result last (0.2 s after the last hat). The game logic and the log are not delayed, only the sounds and particles. | `PuzzleFeedback` (`firstVerdictDelay`, `secondsBetweenHats`, `resultDelayAfterHats`) |
| F8 | The pocket-watch board on the wall shows the number of right hats and the time as before. The numbers are dark ink in a serif font on parchment plates in the watch's two windows, and the watch is solid. A small caption above the score says what it counts ("CORRECT HATS" / "SOMBREROS CORRECTOS"). Under it are five identical hat icons that light up from the left, one for each right hat (the rest are faint), with the number "3/5" in small print below them. The icons show how many hats are right, never which ones. The icons and the number pop for a moment when the count changes, and everything turns green at 5/5 (back to ink colour if a later check has fewer). A parchment plaque with a gold border, 2.80 x 0.47 m, hangs under the watch just above the statue heads and shows the controls for the mode and the distance that is running, in three short lines (movement, `Hat:`, `Check:`) in English or Spanish: Desktop look with the mouse, move with WASD/arrows, take or place a hat with E or click, check by aiming at the red button; VR short distance move and turn with the sticks, hold the grip to take a hat and let go over a stand, touch the red button; VR long distance has no walking (only turning), point and hold the grip, let go over a stand, point at the red button and press the trigger. **The hint card:** when a hat is picked up, its clue appears on a card of the same parchment style, size and place (the six `Clue` panels, `Assets/Scenes/PuzzleScene.unity`, text from `Text_Contens`), and the controls plaque fades out while the card is shown and returns when the hat is let go. The card is above the statues, so it no longer covers their faces. The clue wording did not change. The score, the time and the log are not changed. | `ScoreBoardVisuals`, `StopwatchScore.HatsChanged`, `ControlsHint`, `HintPlaque`, `HideWhileClueShown`, `ShowClueOnGrab` |
| F9 | The room is a warmer, lived-in Victorian room: light post-processing (neutral tonemapping, a little bloom, slightly less saturated colours), baked lighting (soft shadows and contact darkness, a baked reflection probe so shiny surfaces such as the floor reflect the room), and decoration along the walls: a sofa, two sideboards with a gramophone, a lamp and a book, and a clock on the back wall; an armchair and a sideboard on each side wall (a globe on the right one). The sconces glow amber. The decoration stays at the walls, away from the table, the hat racks and the stands, and none of it is between the player and a hat or a stand. **The table and the statues:** the five plain limestone busts stand in a shallow arc on one round table (`Statue Table`, 2.4 x 2.1 m, front edge at z 0.27, a dark walnut plank top with a brass band, no colliders), with soft contact shadows under them. The five stands and the small check button are on the front half of the table: the stands are 0.30 to 0.54 m behind the front edge (so a hand can reach them), the button is centred 10 cm from the edge (z 0.37). The stands, their snap points and the statues did not change position when the table was built. Nothing about the game, the score, the time or the log changes. | `Room Post Processing`, `Room Reflection Probe`, `Room Light Probes`, `Decor`, `Statue Table`, `Statue Contact Shadows`, `PuzzleLightingSettings` |
| F10 | **Ambient sound.** Two quiet looping sounds start with the scene: a calm 40 s music loop (`ambient_pad.wav`, a slow pad on four soft chords with a few music-box notes) played flat at volume 0.12 by `Room Ambience`, and a pendulum clock tick-tock (`clock_tick.wav`, 2 s loop) played in 3D at volume 0.5 from the `Back Clock`, behind the player's start position and audible within about 14 m. They are plain `AudioSource`s (no code), the same in Desktop and VR, and are not part of the log. **If the study compares sound conditions, switch them off for the quiet condition.** | `Room Ambience`, `Back Clock` |

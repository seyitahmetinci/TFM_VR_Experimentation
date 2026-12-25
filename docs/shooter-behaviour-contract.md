# Shooter scene: behaviour contract and golden master

Written before refactoring the Shooter scene (`Assets/Scripts/ShootGame/`, now in `Assets/Scenes/Shooter/Scripts/`). The refactor must change the
structure of the code without changing what the game does or what it writes to the logs, so that data from
past and future experiments stays comparable.

Code references are to the code as it was before the refactor.

For every change made since the Unity 6 upgrade, see [changes.md](changes.md).

## 1. Behaviour contract

| # | Rule | Where in the old code |
|---|---|---|
| 1 | At scene start all targets are hidden, a log file is created, one random target appears immediately, and the next swap is scheduled 4 s later. | `TargetManager.Start()` |
| 2 | Every 4 s the current target is hidden and a random one appears. The same target can appear again (changed since, see change 2). The check is `Time.time > tiempo` (strictly greater) and the next tick is scheduled 4 s after the moment the tick was processed. | `TargetManager.Update()` |
| 3 | When a target appears, `Spawned object N: <name>` is logged, but only for the first 15 spawns (`nlogs < 16`). | `TargetManager.Spawn()` |
| 4 | When a bullet hits an object tagged `Disparable`, the target is hidden immediately, the bullet is deactivated and the score goes up by 1. | `Bullet.OnCollisionEnter` |
| 5 | On a hit the log gets `Reaction time: X.XXX seconds` and a blank line. The value is `despawn time - spawn time`, formatted with `F3` using the current culture. | `TargetManager.Despawn()` |
| 6 | After a hit no new target appears until the next 4 s tick. The timer is not reset. | follows from 2 and 4 |
| 7 | If the tick arrives and the target was not hit, the log gets `Manual despawn` and a blank line. The text is a misnomer (it means a miss) but is part of past data. | `TargetManager.Despawn()` |
| 8 | If the target was already hit, the tick that follows writes nothing for the despawn. | `TargetManager.Despawn()` |
| 9 | Spawn, reaction-time and miss lines are written to the local file (`reaction-time-<timestamp>.txt`) and to the `ParticipantSession` log; their blank lines go to the local file only. At the start, each log gets its own header. The end summary (rule 11) goes to the `ParticipantSession` log only. In the `ParticipantSession` log, the start header and the end summary include blank lines. | `TargetManager.SafeAppendLog()`, `InitLogFile()`, `InitSessionLog()`, `OnDestroy()` |
| 10 | When the 60 s countdown ends, `SceneTracker.PreviousScene` and `SceneTracker.shooterScore` are set and `GameOverScene` is loaded (only if `SceneTracker` exists; it lives in RoomScene). | `Countdown.EndShooterSession()` |
| 11 | When the Shooter scene is torn down a summary is written to the `ParticipantSession` log: `=== Shooter Game Ended ===`, end time, `Final Score`, `Total Spawns` (= logged spawns). This comes before the GameOver lines. | `TargetManager.OnDestroy()` |

Notes:

- With a 60 s game and a 4 s tick there are exactly 15 spawns, so the cap in rule 3 is not reached in normal play.
  It would matter if either value is changed.
- Reaction times use the machine's culture. On a machine with a comma decimal separator they print as `1,598`.

## 2. Test cases for the spawn logic

| # | Given | When | Then | Rule |
|---|---|---|---|---|
| 1 | A new round | It starts | One target spawns immediately and spawn #1 is reported (changed since: the first target waits until the head is still, see change 4) | 1 |
| 2 | A target spawned at t=0 | Time is 3.99 s | Nothing happens | 2 |
| 3 | A target spawned at t=0 | Time is exactly 4.00 s | Nothing happens (strictly greater) | 2 |
| 4 | A target spawned at t=0, not hit | Time passes 4.00 s | The target despawns with reason Timeout and a new one spawns | 2, 7 |
| 5 | A tick just happened | The next place is picked | It is at least 45 degrees away from the previous one (covered by `TargetDirectionPickerTests`, not by the spawner tests) | change 3 |
| 6 | A tick happened at t=4.02 | Time advances | The next tick is 4 s after the tick was processed (8.02) | 2 |
| 7 | A target is active | A hit arrives | It despawns with reason Hit, score +1, reaction time = now - spawn time | 4, 5 |
| 8 | A hit just happened | Time passes, before the tick | No new target spawns | 6 |
| 9 | A hit already happened for the current target | The tick arrives | A new target spawns and no despawn is reported | 8 |
| 10 | 15 spawns have been logged | The 16th spawn happens | It spawns but is not logged; the total stays 15 | 3, 11 |
| 11 | A hit already happened for the current target | A second hit arrives | Nothing happens: no second despawn, so no extra point or log line | change 1 |

Logger, score and end-summary cases are added when those parts are extracted.

### Intentional changes from the old behaviour

| # | Old behaviour | New behaviour | Reason | Decided |
|---|---|---|---|---|
| 1 | Nothing prevents a second hit on the same target before the next tick. If it happened, it would add another point and another `Reaction time` line. | Only the first hit on a target counts. | One target should give at most one point. | 2026-11-26 |
| 2 | Each tick picks any of the 6 targets, so a target could appear twice in a row. | Each tick after the first picks one of the other 5 targets, all equally likely. | A bullet fired at the previous target could hit the new one in the same place, giving a point and a false reaction time. | 2026-11-26 |
| 3 | Six fixed places; each tick picked one of the other five. | One target on a circle of 13 m around the player's head, at the height of the head, anywhere in 360 degrees, at least 45 degrees from the previous target. Replaces change 2. | Wider and fairer range of directions for the experiment, approved by the professor. | 2026-12-04 |
| 4 | The first target appeared at once. | The first target appears when the head height has been still for 5 frames (at most 2 s). The 4 s timer starts then. | In Desktop the player falls about 0.75 m at the start, so the first target would be at the wrong height. | 2026-12-04 |
| 5 | `Spawned object N: <marker name>` (`ObjetivoRea4`). | `Spawned object N: Target`. Rule 3 otherwise unchanged. | There is one target now. If an outside script reads the name, it breaks: to ask the developer. | 2026-12-04 |

For change 1: in the 56 reaction-time logs stored in `Assets/Logs`, no two `Reaction time` lines appear for the same
logged spawn. After the 15th spawn the logs cannot show this, because later spawns are not logged. The case has not
been reproduced in the game.

For change 2: two Desktop test rounds on 2026-11-26 each recorded a hit just after a target reappeared in the same
place (0.062 s and 0.214 s), with no new shot in the Console between the spawn and the hit. The cause, an earlier
bullet still in flight, is inferred from that message order. In the 56 stored logs, 2 of 345 reaction times are under
0.5 s: 0.290 s (same target as the spawn before, `reaction-time-20251218-105947.txt`) and 0.102 s (a different target,
cause unknown, `reaction-time-20251219-132834.txt`).

Changes 2 and 3 alter the target sequence, so rounds recorded before and after it follow slightly different rules. This still
needs to be confirmed with the supervising professor.

## 3. Golden master (captured from the old code)

Method: the Shooter scene was played in Desktop mode, variant `V1_Basic_Version`, for the full 60 s with a scripted
player. Spawns 1, 4, 7, 10 and 13 were meant to be misses; on all other spawns a real bullet was fired 1.5 s after the
spawn. Targets are random, so a later comparison must ignore target names and exact times and compare the structure of
the lines, the counts and the score.

- Run 1 used the Shooter scene on its own, so only the local log file was written (`SceneTracker` and
  `ParticipantSession` do not exist outside RoomScene and the start menu).
- Run 2 added a temporary `ParticipantSession` and `SceneTracker` before the scene started, which captures rules 9 to 11.
  In run 2 spawns 7 and 13 were hit by a person clicking in the Game view during the run, not by the script
  (human-looking reaction times of 1.43 s and 1.06 s, and no `FIRED` line).

What to look for in the captures:

- The local file has a blank line after each entry; the session log does not.
- Misses read `Manual despawn`; hits read `Reaction time: X.XXX seconds`.
- Ticks are at 4.00 s, 8.00 s, 12.00 s and so on, drifting slightly (20.01, 48.02).
- Run 2 ends with `SceneTracker: shooterScore=12 PreviousScene=ShooterScene`.

### 3.1 Run 1 (local log only)

```text
SCENARIO: miss on spawns 1,4,7,10,13; hit (real bullet, 1.5 s after spawn) on all others
logPath=Assets/Logs/1-ShooterSceneLogs\reaction-time-20261125-205153.txt
[t=0.35] SPAWN #1 -> ObjetivoRea1  | plan: MISS
[t=4.00] SPAWN #2 -> ObjetivoRea2  | plan: HIT
[t=5.50] FIRED bullet at ObjetivoRea2
[t=5.60] score is now 1
[t=8.00] SPAWN #3 -> ObjetivoRea  | plan: HIT
[t=9.51] FIRED bullet at ObjetivoRea
[t=9.60] score is now 2
[t=12.00] SPAWN #4 -> ObjetivoRea  | plan: MISS
[t=16.00] SPAWN #5 -> ObjetivoRea4  | plan: HIT
[t=17.51] FIRED bullet at ObjetivoRea4
[t=17.62] score is now 3
[t=20.01] SPAWN #6 -> ObjetivoRea2  | plan: HIT
[t=21.51] FIRED bullet at ObjetivoRea2
[t=21.60] score is now 4
[t=24.01] SPAWN #7 -> ObjetivoRea1  | plan: MISS
[t=28.01] SPAWN #8 -> ObjetivoRea4  | plan: HIT
[t=29.51] FIRED bullet at ObjetivoRea4
[t=29.62] score is now 5
[t=32.01] SPAWN #9 -> ObjetivoRea3  | plan: HIT
[t=33.51] FIRED bullet at ObjetivoRea3
[t=33.60] score is now 6
[t=36.01] SPAWN #10 -> ObjetivoRea1  | plan: MISS
[t=40.01] SPAWN #11 -> ObjetivoRea3  | plan: HIT
[t=41.51] FIRED bullet at ObjetivoRea3
[t=41.60] score is now 7
[t=44.01] SPAWN #12 -> ObjetivoRea2  | plan: HIT
[t=45.52] FIRED bullet at ObjetivoRea2
[t=45.60] score is now 8
[t=48.02] SPAWN #13 -> ObjetivoRea2  | plan: MISS
[t=52.02] SPAWN #14 -> ObjetivoRea4  | plan: HIT
[t=53.52] FIRED bullet at ObjetivoRea4
[t=53.64] score is now 9
[t=56.02] SPAWN #15 -> ObjetivoRea5  | plan: HIT
[t=57.52] FIRED bullet at ObjetivoRea5
[t=57.64] score is now 10
[t=59.99] scene is now 'GameOverScene'
--- SceneTracker: no instance
--- LOCAL LOG FILE (Assets/Logs/1-ShooterSceneLogs\reaction-time-20261125-205153.txt) ---
Reaction time Log Inmersive
Created: 25-11-2026 20:51:53
=====================================

Spawned object 1: ObjetivoRea1
Manual despawn

Spawned object 2: ObjetivoRea2
Reaction time: 1.598 seconds

Spawned object 3: ObjetivoRea
Reaction time: 1.597 seconds

Spawned object 4: ObjetivoRea
Manual despawn

Spawned object 5: ObjetivoRea4
Reaction time: 1.616 seconds

Spawned object 6: ObjetivoRea2
Reaction time: 1.595 seconds

Spawned object 7: ObjetivoRea1
Manual despawn

Spawned object 8: ObjetivoRea4
Reaction time: 1.611 seconds

Spawned object 9: ObjetivoRea3
Reaction time: 1.589 seconds

Spawned object 10: ObjetivoRea1
Manual despawn

Spawned object 11: ObjetivoRea3
Reaction time: 1.587 seconds

Spawned object 12: ObjetivoRea2
Reaction time: 1.585 seconds

Spawned object 13: ObjetivoRea2
Manual despawn

Spawned object 14: ObjetivoRea4
Reaction time: 1.621 seconds

Spawned object 15: ObjetivoRea5
Reaction time: 1.620 seconds


```

### 3.2 Run 2 (session log, local log and score hand-off)

```text
RUN 2 (with ParticipantSession + SceneTracker present before Start)
SCENARIO: miss on spawns 1,4,7,10,13; hit (real bullet, 1.5 s after spawn) on all others
ParticipantSession.Instance=True SceneTracker.Instance=True
localLogPath=Assets/Logs/1-ShooterSceneLogs\reaction-time-20261125-205547.txt
[t=2.55] SPAWN #1 -> ObjetivoRea4  | plan: MISS
[t=4.00] SPAWN #2 -> ObjetivoRea5  | plan: HIT
[t=5.50] FIRED bullet at ObjetivoRea5
[t=5.62] score is now 1
[t=8.00] SPAWN #3 -> ObjetivoRea3  | plan: HIT
[t=9.50] FIRED bullet at ObjetivoRea3
[t=9.60] score is now 2
[t=12.00] SPAWN #4 -> ObjetivoRea5  | plan: MISS
[t=16.00] SPAWN #5 -> ObjetivoRea4  | plan: HIT
[t=17.50] FIRED bullet at ObjetivoRea4
[t=17.63] score is now 3
[t=20.00] SPAWN #6 -> ObjetivoRea4  | plan: HIT
[t=21.50] FIRED bullet at ObjetivoRea4
[t=21.62] score is now 4
[t=24.01] SPAWN #7 -> ObjetivoRea  | plan: MISS
[t=25.44] score is now 5
[t=28.01] SPAWN #8 -> ObjetivoRea4  | plan: HIT
[t=29.51] FIRED bullet at ObjetivoRea4
[t=29.62] score is now 6
[t=32.01] SPAWN #9 -> ObjetivoRea2  | plan: HIT
[t=33.51] FIRED bullet at ObjetivoRea2
[t=33.60] score is now 7
[t=36.01] SPAWN #10 -> ObjetivoRea5  | plan: MISS
[t=40.01] SPAWN #11 -> ObjetivoRea2  | plan: HIT
[t=41.51] FIRED bullet at ObjetivoRea2
[t=41.60] score is now 8
[t=44.01] SPAWN #12 -> ObjetivoRea4  | plan: HIT
[t=45.52] FIRED bullet at ObjetivoRea4
[t=45.62] score is now 9
[t=48.02] SPAWN #13 -> ObjetivoRea5  | plan: MISS
[t=49.08] score is now 10
[t=52.02] SPAWN #14 -> ObjetivoRea2  | plan: HIT
[t=53.52] FIRED bullet at ObjetivoRea2
[t=53.60] score is now 11
[t=56.02] SPAWN #15 -> ObjetivoRea2  | plan: HIT
[t=57.52] FIRED bullet at ObjetivoRea2
[t=57.60] score is now 12
[t=59.99] scene is now 'GameOverScene'
--- SceneTracker: shooterScore=12 PreviousScene=ShooterScene
--- SESSION LOG FILE (<persistentDataPath>/Participant()-20261125-205547-log.txt) ---
Participant: 
Session start: 25-11-2026 20:55:47
=========================================


=== Shooter Game - Reaction Time Log ===
Mode: Desktop
Started: 25-11-2026 20:55:47

Spawned object 1: ObjetivoRea4
Manual despawn
Spawned object 2: ObjetivoRea5
Reaction time: 1.620 seconds
Spawned object 3: ObjetivoRea3
Reaction time: 1.599 seconds
Spawned object 4: ObjetivoRea5
Manual despawn
Spawned object 5: ObjetivoRea4
Reaction time: 1.618 seconds
Spawned object 6: ObjetivoRea4
Reaction time: 1.617 seconds
Spawned object 7: ObjetivoRea
Reaction time: 1.433 seconds
Spawned object 8: ObjetivoRea4
Reaction time: 1.613 seconds
Spawned object 9: ObjetivoRea2
Reaction time: 1.591 seconds
Spawned object 10: ObjetivoRea5
Manual despawn
Spawned object 11: ObjetivoRea2
Reaction time: 1.588 seconds
Spawned object 12: ObjetivoRea4
Reaction time: 1.605 seconds
Spawned object 13: ObjetivoRea5
Reaction time: 1.063 seconds
Spawned object 14: ObjetivoRea2
Reaction time: 1.583 seconds
Spawned object 15: ObjetivoRea2
Reaction time: 1.582 seconds

=== Shooter Game Ended ===
End time: 25-11-2026 20:56:51
Final Score: 12
Total Spawns: 15

[GameOver] From scene 'ShooterScene' - Score = 12
Session finished.


--- LOCAL LOG FILE (Assets/Logs/1-ShooterSceneLogs\reaction-time-20261125-205547.txt) ---
Reaction time Log Inmersive
Created: 25-11-2026 20:55:47
=====================================

Spawned object 1: ObjetivoRea4
Manual despawn

Spawned object 2: ObjetivoRea5
Reaction time: 1.620 seconds

Spawned object 3: ObjetivoRea3
Reaction time: 1.599 seconds

Spawned object 4: ObjetivoRea5
Manual despawn

Spawned object 5: ObjetivoRea4
Reaction time: 1.618 seconds

Spawned object 6: ObjetivoRea4
Reaction time: 1.617 seconds

Spawned object 7: ObjetivoRea
Reaction time: 1.433 seconds

Spawned object 8: ObjetivoRea4
Reaction time: 1.613 seconds

Spawned object 9: ObjetivoRea2
Reaction time: 1.591 seconds

Spawned object 10: ObjetivoRea5
Manual despawn

Spawned object 11: ObjetivoRea2
Reaction time: 1.588 seconds

Spawned object 12: ObjetivoRea4
Reaction time: 1.605 seconds

Spawned object 13: ObjetivoRea5
Reaction time: 1.063 seconds

Spawned object 14: ObjetivoRea2
Reaction time: 1.583 seconds

Spawned object 15: ObjetivoRea2
Reaction time: 1.582 seconds


```

## 4. Comparison after connecting TargetSpawner (2026-11-26, commit 9129070)

The same scripted 60 s round was played on the new code, with `ParticipantSession` and `SceneTracker` present.

- With target names, dates, scores and each outcome line (`Reaction time` or `Manual despawn`) masked, the local log
  and the session log have identical structure to run 2 (48 and 47 lines).
- 15 spawns, 12 reaction-time lines, 3 `Manual despawn` lines, `shooterScore=12`, `PreviousScene=ShooterScene`.
- Ticks fell on 4 s steps as before, and scripted hits gave reaction times of about 1.6 s as before.
- Spawns 4 and 7 were meant to be misses but were hit. The editor log shows shots from the pistol's input action
  during the run, which the script does not use, so these were manual input.
- Not covered by this run: a second hit on the same target (covered only by the unit test), variants other than
  `V1_Basic_Version`, and VR mode.

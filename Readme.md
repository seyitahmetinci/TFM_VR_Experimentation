# Designing Immersive Experiences in VR: Evaluation of Multisensory Stimuli and Interaction Methods

[![Summary of the VR Minigames](https://img.youtube.com/vi/wEX7w1azYsc/0.jpg)](https://youtu.be/wEX7w1azYsc)

> 🎮 Click the image to watch a short video of the original three minigames.

## 📌 Overview

This project is the result of the Master’s Thesis developed within the **Master in Software and Systems (MUSS)** at **Universidad Politécnica de Madrid**. It explores how **multisensory stimuli** (spatial audio, haptic feedback, dynamic visuals) and **advanced interaction methods** (voice, gaze) influence **immersion** and **presence** in virtual reality environments.

Starting from a basic shooting prototype in Unity, the project evolved into an **experimental VR platform** of **four minigames**, running on **Unity 6** with **OpenXR**. Each one can be played in **Desktop** or **VR** mode. **English** and **Spanish** are supported and chosen on the start screen (it begins in the computer’s language), though the Navigation spoken directions and the experimenter screen are only in English.

## 🧩 Games

| Game | What it tests | Versions |
|---|---|---|
| **Shooter** | Spatial awareness and reaction time | Basic, Spatial sound, Voice control (say "shoot"), Eye control (VR only) |
| **Obstacle Course** | Motor coordination and locomotion | Controller, Teleport, Walk |
| **Puzzle** ("Who wears which hat?") | Reasoning and object manipulation | Short distance, Long distance |
| **Navigation** | Finding the way through a maze | Guides: road line, humanoid agent, verbal agent |

Each minigame was designed to evaluate different aspects of human-computer interaction in VR.

In the Obstacle Course the three versions play the same course (a winding 0.5 m beam, a moving platform, a loop and a switchback). VR players cannot jump, so they cannot take the shortcuts the desktop jump allows. In the Teleport version only the pads within 8 m of the player can be chosen. Results of the older, easier course are not comparable with the current ones.

In the Shooter, Desktop mode draws an aiming ray from the gun and VR mode does not, so keep this in mind when comparing the two. The ray turns magenta when it is on a target (yellow on scenery, green on nothing), which is help that VR players do not get.

A session goes: **start menu** (enter the participant ID) → **room** (choose mode, game and version) → **game** → **game over**. The Exit button on the game over screen goes back to the start menu, ready for the next participant; the **Quit** button in the corner of the start menu closes the program.

## ⚙️ Key Features

- **Fully modular design**: Dynamic activation of stimuli and interaction modes.
- **Eye tracking**: Used for targeting and interaction in the shooter.
- **Voice commands**: Trigger the action with voice (e.g., saying "shoot").
- **Realistic locomotion**: Includes teleportation, joystick movement, and fake walking using foot trackers.
- **Object interaction**: Grab and release items either directly or remotely.
- **Experimental-ready structure**: Designed for future empirical studies comparing interaction methods and sensory setups.

## 🔧 Requirements

- **Windows PC**
- **Unity 6000.5.5f1** (URP, XR Interaction Toolkit 3.5.1, OpenXR 1.17.1)
- **Git LFS**, needed to download some of the project files
- For VR: a PC headset such as **HTC Vive Pro Eye** (SteamVR) or **Meta Quest** (Quest Link), set as the active OpenXR runtime
  - Eye control needs the Vive Pro Eye and its SRanipal software
  - Walk uses Vive Trackers on the feet if there are any, and arm swinging otherwise

## 🚀 Getting started

1. Install Git LFS, then clone the repository.
2. Open the folder in Unity Hub with the Unity version above. The first import takes a while.
3. Open `Assets/Scenes/StartMenu/0-StartMenu.unity` and press **Play**.

## 📦 Building

Use **File → Build Profiles → Windows → Build**. The result is one program that offers both Desktop and VR. Leave *Development Build* unticked for a build that participants will use, and set *Compression Method* to **LZ4HC** to keep it small (this setting is remembered per computer, not saved in the project).

The project is set to **IL2CPP**, which needs the *Windows Build Support (IL2CPP)* module from Unity Hub. For a quick test build you can switch *Scripting Backend* to **Mono** in Player Settings instead.

## 📊 Logs and data

All games write text logs into one folder:

- in the editor: `Assets/Logs/`
- in a build: a `Logs/` folder next to the `.exe`

| Subfolder | Contents |
|---|---|
| `0-StartMenuLogs` | One file per participant session, with the result of the game |
| `1-ShooterSceneLogs` | Reaction time of every target, and which version each round used |
| `2-PlatformSceneLogs` | Obstacle Course falls and finishes: one file per run (participant ID, date and time in its name) and one shared file with every run. Also which version each run used |
| `3-PuzzleSceneLogs` | Every grab, hint and mistake, and which version each run used |

### One spreadsheet for all results

This needs Python 3 (no extra libraries).

Open the `Logs` folder (`Assets/Logs/` in the project, or the one next to the `.exe` in a build) and double-click `Make spreadsheet.bat`. Every Windows build puts it there.

The spreadsheet then opens by itself and the black window closes; the window stays open only if something went wrong, with the reason.

This creates `summary.xlsx` (the one that opens, with the columns already sized) and `summary.csv` (the same rows as plain text, for analysis scripts) in the same folder, with one row per finished game: participant, date and time, game, mode, version, walking method (Obstacle Course Walk in VR: foot trackers or arm swing) and the results (time, success, falls, score, missed targets, reaction time, guided and unguided times).

- Run it again whenever there are new sessions. Both files are rebuilt from all the logs, so nothing is listed twice.
- Anything you type into them is lost the next time, so save your own copy under another name before working on it.
- Close them in Excel before running it again.
- Keep the log files: a result is only listed while its log exists.

### Navigation data

Navigation also records movement and gaze into a **MongoDB** database (`localhost:27017`, database `test`, collection `tfg`). Without a running database the game still works, but this detail is **not saved**.

The analysis of that data needs `pandas`, `numpy`, `pymongo`, `python-dotenv`, `matplotlib`, `seaborn`, `pillow`, `reportlab`, `plotly` and `streamlit`. Run it from `Assets/Analysis`:

```
python -m python_analysis.vr_analysis
```

## 🗂️ Project layout

| Folder in `Assets` | Contents |
|---|---|
| `Scenes` | One folder per scene: the four games (Navigation, ObstacleCourse, Puzzle, Shooter) and the start menu, room, game over and experimenter screens |
| `Shared` | Scripts, prefabs and settings used by several scenes |
| `Analysis` | Python tools and the database logger |
| `Logs` | Logs written while playing in the editor, and the spreadsheet tool |
| `ThirdParty` | Downloaded packs and libraries |

Tests are in **Window → General → Test Runner**. Changes made since the Unity 6 upgrade are listed in [`docs/changes.md`](docs/changes.md).

## ⚠️ Not yet tested on real hardware

Eye control with the Vive Pro Eye and walking with foot trackers still need a test in the lab.

The current Obstacle Course has been tried on the desktop and with a simulated headset only. Nobody has played it in a real headset, so the pad aiming in the Teleport version (how comfortable the hops feel, the 8 m reach) and the arm-swing walking are still open.

## 🧪 Experimental Design (Not Executed Yet)

The system was prepared for a rigorous **within-subjects cross** experimental design to analyze:
- **Presence** (using Igroup Presence Questionnaire - IPQ)
- **Cognitive load**
- **User satisfaction**
- **Performance metrics** (time, errors)

The study includes **stratified randomization** and blocking based on users' susceptibility to motion sickness.

## 👨‍💻 Author

**Sebastian Gonzalo Andrade Guanoquiza**  
Tutor: Dr. Angélica de Antonio Jiménez  
Universidad Politécnica de Madrid – ETSI Informáticos  
July 2025

"""
Builds one spreadsheet from the games' text logs: one row for each finished game.

It lives in the Logs folder, both in the project and in a build, and reads the logs around it.
Run it by double-clicking "Make spreadsheet.bat", or with:   python summarize_logs.py
It creates:    summary.csv in the same folder   (opens in Excel)

To read a Logs folder somewhere else:   python summarize_logs.py --logs "C:/MyBuild/Logs"

It only reads the logs, it never changes them.
It needs nothing besides Python itself.
"""

import argparse
import csv
import re
import sys
from datetime import datetime
from pathlib import Path

OWN_FOLDER = Path(__file__).resolve().parent

COLUMNS = [
    "participant", "date", "session_start", "game", "mode", "version",
    "time_s", "success_percent", "score", "targets_missed", "avg_reaction_time_s",
    "guided_s", "unguided_s", "log_file",
]

GAME_NAMES = {
    "ShooterScene": "Shooter",
    "PuzzleScene": "Puzzle",
    "ObstacleCourseScene": "Obstacle Course",
    "NavigationScene": "Navigation",
}

# Some computers write 40.9 and others 40,9
NUMBER = r"(\d+(?:[.,]\d+)?)"


def to_number(text):
    return float(text.replace(",", "."))


def find_number(label, text):
    match = re.search(label + r"\s*=\s*" + NUMBER, text)
    return to_number(match.group(1)) if match else ""


def read_text(path):
    return path.read_text(encoding="utf-8-sig", errors="replace")


def start_of(log_file):
    """The session start, taken from the file name because it is written the same on every computer."""
    match = re.search(r"(\d{8}-\d{6})", log_file.name)
    return datetime.strptime(match.group(1), "%Y%m%d-%H%M%S") if match else None


def game_row(result_line, game_lines):
    """One row, from a '[GameOver]' line and the lines the game wrote before it."""
    scene = re.search(r"From scene '(\w+)'", result_line)
    if not scene or scene.group(1) not in GAME_NAMES:
        return None

    game = GAME_NAMES[scene.group(1)]
    row = {"game": game}
    text = "\n".join(game_lines)

    mode = re.search(r"^Mode: (Desktop|VR)", text, re.MULTILINE)
    if mode:
        row["mode"] = mode.group(1)

    if game == "Shooter":
        reaction_times = [to_number(t) for t in re.findall(r"^Reaction time: " + NUMBER, text, re.MULTILINE)]
        row["score"] = int(find_number("Score", result_line))
        if "Spawned object" in text:  # very old logs have no line per target: leave it empty, not 0
            row["targets_missed"] = len(re.findall(r"^Manual despawn", text, re.MULTILINE))
        if reaction_times:
            row["avg_reaction_time_s"] = round(sum(reaction_times) / len(reaction_times), 3)
    elif game == "Puzzle":
        row["time_s"] = find_number("Time", result_line)
        row["success_percent"] = find_number("Accuracy", result_line)
    elif game == "Obstacle Course":
        row["time_s"] = find_number("Time", result_line)
        row["success_percent"] = find_number("Success", result_line)
    elif game == "Navigation":
        lobby = re.search(r"^Lobby: Guide = (.+)$", text, re.MULTILINE)
        if lobby:
            row["version"] = lobby.group(1).strip()
        row["guided_s"] = find_number("Guided", result_line)
        row["unguided_s"] = find_number("Unguided", result_line)

    return row


def rows_of_session(log_file):
    """The finished games of one participant file."""
    lines = read_text(log_file).splitlines()
    name = re.search(r"^Participant: (.*)$", "\n".join(lines), re.MULTILINE)
    start = start_of(log_file)

    rows = []
    game_lines = []
    for line in lines:
        if not line.startswith("[GameOver]"):
            game_lines.append(line)
            continue

        row = game_row(line, game_lines)
        game_lines = []
        if row:
            row["participant"] = name.group(1).strip() if name else "Unknown"
            row["date"] = start.strftime("%Y-%m-%d") if start else ""
            row["session_start"] = start.strftime("%H:%M:%S") if start else ""
            row["log_file"] = log_file.name
            rows.append(row)
    return rows


def read_runs(runs_file):
    """The lines of a run list, which say the version and mode of each run."""
    runs = []
    if not runs_file.exists():
        return runs

    for line in read_text(runs_file).splitlines():
        parts = [part.strip() for part in line.split("|")]
        if len(parts) < 4:
            continue
        try:
            time = datetime.strptime(parts[0], "%Y-%m-%d %H:%M:%S")
        except ValueError:
            continue  # the header line
        runs.append({"time": time, "participant": parts[1], "version": parts[2], "mode": parts[3]})
    return runs


def add_run_details(rows, game, runs, session_start, next_session_start):
    """
    Fills in version and mode for a result of the given game, from that game's run list.
    The run that finished is the participant's last one started during this session.
    """
    results = [row for row in rows if row["game"] == game]
    if len(results) != 1 or session_start is None:
        return  # with several results there is no safe way to tell the runs apart

    matching = [
        run for run in runs
        if run["participant"] == results[0]["participant"]
        and session_start <= run["time"] < next_session_start
    ]
    if matching:
        results[0]["version"] = matching[-1]["version"]
        results[0]["mode"] = matching[-1]["mode"]


def summarize(logs_folder, run_lists):
    """All rows, oldest first, and how many participant files had no finished game."""
    files = sorted(logs_folder.glob("Participant*.txt"), key=lambda f: start_of(f) or datetime.min)
    runs_by_game = {game: read_runs(runs_file) for game, runs_file in run_lists.items()}

    rows = []
    unfinished = 0
    for index, log_file in enumerate(files):
        session_rows = rows_of_session(log_file)
        if not session_rows:
            unfinished += 1
            continue

        next_start = start_of(files[index + 1]) if index + 1 < len(files) else None
        for game, runs in runs_by_game.items():
            add_run_details(session_rows, game, runs, start_of(log_file), next_start or datetime.max)
        rows.extend(session_rows)

    return rows, unfinished


def write_csv(rows, path):
    # utf-8-sig lets Excel show accented names correctly
    with open(path, "w", newline="", encoding="utf-8-sig") as file:
        writer = csv.DictWriter(file, fieldnames=COLUMNS)
        writer.writeheader()
        writer.writerows(rows)


def main():
    parser = argparse.ArgumentParser(description="Make a spreadsheet from the games' logs.")
    parser.add_argument("--logs", type=Path, default=OWN_FOLDER,
                        help="the Logs folder (default: the folder this script is in)")
    logs = parser.parse_args().logs

    participant_files = logs / "0-StartMenuLogs"
    if not participant_files.is_dir():
        sys.exit(f"No participant logs found: {participant_files}")

    run_lists = {
        "Shooter": logs / "1-ShooterSceneLogs" / "shooter-runs.txt",
        "Obstacle Course": logs / "2-PlatformSceneLogs" / "ObstacleCourse-runs.txt",
        "Puzzle": logs / "3-PuzzleSceneLogs" / "puzzle-runs.txt",
    }
    rows, unfinished = summarize(participant_files, run_lists)

    out = logs / "summary.csv"
    try:
        write_csv(rows, out)
    except PermissionError:
        sys.exit(f"Could not write {out}. If it is open in Excel, close it and run this again.")

    print(f"{len(rows)} finished games written to {out}")
    print(f"{unfinished} participant files had no finished game and were left out")


if __name__ == "__main__":
    main()

"""
Builds one spreadsheet from the games' text logs: one row for each finished game.

It lives in the Logs folder, both in the project and in a build, and reads the logs around it.
Run it by double-clicking "Make spreadsheet.bat", or with:   python summarize_logs.py
It creates, in the same folder:
    summary.xlsx   for reading in Excel, with the columns already wide enough
    summary.csv    the same rows as plain text, for analysis scripts

To read a Logs folder somewhere else:   python summarize_logs.py --logs "C:/MyBuild/Logs"

It only reads the logs, it never changes them.
It needs nothing besides Python itself.
"""

import argparse
import csv
import re
import sys
import zipfile
from datetime import datetime
from pathlib import Path
from xml.sax.saxutils import escape

OWN_FOLDER = Path(__file__).resolve().parent

COLUMNS = [
    "participant", "date", "session_start", "game", "mode", "version", "walking_method",
    "time_s", "success_percent", "falls", "score", "targets_missed", "avg_reaction_time_s",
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


def falls_from(success_percent):
    """
    The course's success rate is 1 out of (falls + 1), so it gives the number of falls back.
    Below 3 % two different counts can be written the same way, so the cell is left empty.
    """
    if success_percent == "" or success_percent < 3:
        return ""
    return round(100 / success_percent) - 1


def last_value(label, text):
    """The text after 'label: ' on its line, the last time it appears (a file can hold several games)."""
    found = re.findall(r"^" + label + r": (.+)$", text, re.MULTILINE)
    return found[-1].strip() if found else ""


def run_details(text, logs_root):
    """
    What happened during a run. Every game writes the same short block into the participant file, with the name of
    its own log file ("Run log:"), and the details are in that file, in the game's folder.
    Older participant files carry the details themselves, so without a run log the text is used as it is.
    """
    name = last_value("Run log", text)
    if name and logs_root:
        for folder in logs_root.iterdir():
            candidate = folder / name
            if folder.is_dir() and candidate.is_file():
                return read_text(candidate)
    return text


def game_row(result_line, game_lines, logs_root=None):
    """One row, from a '[GameOver]' line and the lines the game wrote before it."""
    scene = re.search(r"From scene '(\w+)'", result_line)
    if not scene or scene.group(1) not in GAME_NAMES:
        return None

    game = GAME_NAMES[scene.group(1)]
    row = {"game": game}
    text = "\n".join(game_lines)

    mode = last_value("Mode", text)
    if mode in ("Desktop", "VR"):
        row["mode"] = mode

    version = last_value("Version", text)
    if version and version != "Unknown":
        row["version"] = version

    walking_method = last_value("Walking method", text)
    if walking_method:
        row["walking_method"] = walking_method

    if game == "Shooter":
        details = run_details(text, logs_root)
        reaction_times = [to_number(t) for t in re.findall(r"^Reaction time: " + NUMBER, details, re.MULTILINE)]
        row["score"] = int(find_number("Score", result_line))
        if "Spawned object" in details:  # very old logs have no line per target: leave it empty, not 0
            row["targets_missed"] = len(re.findall(r"^Manual despawn", details, re.MULTILINE))
        if reaction_times:
            row["avg_reaction_time_s"] = round(sum(reaction_times) / len(reaction_times), 3)
    elif game == "Puzzle":
        row["time_s"] = find_number("Time", result_line)
        row["success_percent"] = find_number("Accuracy", result_line)
    elif game == "Obstacle Course":
        row["time_s"] = find_number("Time", result_line)
        row["success_percent"] = find_number("Success", result_line)
        row["falls"] = falls_from(row["success_percent"])
    elif game == "Navigation":
        lobby = re.search(r"^Lobby: Guide = (.+)$", text, re.MULTILINE)
        if lobby and "version" not in row:  # older files: the lobby line is the version
            row["version"] = lobby.group(1).strip()
        row["guided_s"] = find_number("Guided", result_line)
        row["unguided_s"] = find_number("Unguided", result_line)

    return row


def rows_of_session(log_file, logs_root=None):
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

        row = game_row(line, game_lines, logs_root)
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
        walking = parts[4] if len(parts) > 4 else ""  # only for Obstacle Course Walk in VR
        runs.append({"time": time, "participant": parts[1], "version": parts[2], "mode": parts[3],
                     "walking": walking})
    return runs


def add_run_details(rows, game, runs, session_start, next_session_start):
    """
    Fills in version, mode and walking method for a result of the given game, from that game's run list.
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
        # The participant file says it itself in newer logs; the run list fills in what is missing (older logs)
        for column, key in (("version", "version"), ("mode", "mode"), ("walking_method", "walking")):
            if not results[0].get(column):
                results[0][column] = matching[-1][key]


def summarize(logs_folder, run_lists, logs_root=None):
    """All rows, oldest first, and how many participant files had no finished game."""
    files = sorted(logs_folder.glob("Participant*.txt"), key=lambda f: start_of(f) or datetime.min)
    runs_by_game = {game: read_runs(runs_file) for game, runs_file in run_lists.items()}

    rows = []
    unfinished = 0
    for index, log_file in enumerate(files):
        session_rows = rows_of_session(log_file, logs_root)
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


# An .xlsx file is a zip of small XML files. These are the ones that never change.
XML_START = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
SHEET_NS = 'xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"'
RELATIONS_NS = 'xmlns="http://schemas.openxmlformats.org/package/2006/relationships"'
RELATION = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
CONTENT = "application/vnd.openxmlformats-officedocument.spreadsheetml"

XLSX_PARTS = {
    "[Content_Types].xml":
        '<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">'
        '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
        f'<Override PartName="/xl/workbook.xml" ContentType="{CONTENT}.sheet.main+xml"/>'
        f'<Override PartName="/xl/styles.xml" ContentType="{CONTENT}.styles+xml"/>'
        f'<Override PartName="/xl/worksheets/sheet1.xml" ContentType="{CONTENT}.worksheet+xml"/>'
        '</Types>',
    "_rels/.rels":
        f'<Relationships {RELATIONS_NS}>'
        f'<Relationship Id="rId1" Type="{RELATION}/officeDocument" Target="xl/workbook.xml"/>'
        '</Relationships>',
    "xl/workbook.xml":
        f'<workbook {SHEET_NS} xmlns:r="{RELATION}">'
        '<sheets><sheet name="Results" sheetId="1" r:id="rId1"/></sheets></workbook>',
    "xl/_rels/workbook.xml.rels":
        f'<Relationships {RELATIONS_NS}>'
        f'<Relationship Id="rId1" Type="{RELATION}/worksheet" Target="worksheets/sheet1.xml"/>'
        f'<Relationship Id="rId2" Type="{RELATION}/styles" Target="styles.xml"/>'
        '</Relationships>',
    # Style 0 is normal text, style 1 is bold
    "xl/styles.xml":
        f'<styleSheet {SHEET_NS}>'
        '<fonts count="2"><font><sz val="11"/><name val="Calibri"/></font>'
        '<font><b/><sz val="11"/><name val="Calibri"/></font></fonts>'
        '<fills count="2"><fill><patternFill patternType="none"/></fill>'
        '<fill><patternFill patternType="gray125"/></fill></fills>'
        '<borders count="1"><border/></borders>'
        '<cellStyleXfs count="1"><xf/></cellStyleXfs>'
        '<cellXfs count="2"><xf/><xf fontId="1" applyFont="1"/></cellXfs>'
        '</styleSheet>',
}


def xlsx_cell(reference, value, style=0):
    if value == "":
        return ""
    if isinstance(value, (int, float)):
        return f'<c r="{reference}"><v>{value}</v></c>'
    # A few control characters are not allowed in XML at all
    text = escape(re.sub(r"[\x00-\x08\x0b\x0c\x0e-\x1f]", "", str(value)))
    return f'<c r="{reference}" s="{style}" t="inlineStr"><is><t>{text}</t></is></c>'


def write_xlsx(rows, path):
    """The same table as the CSV, with a bold header that stays in view and columns that fit."""
    table = [COLUMNS] + [[row.get(column, "") for column in COLUMNS] for row in rows]
    letters = [chr(ord("A") + index) for index in range(len(COLUMNS))]

    columns = ""
    for index in range(len(COLUMNS)):
        width = max(len(str(line[index])) for line in table) + 3
        columns += f'<col min="{index + 1}" max="{index + 1}" width="{width}" customWidth="1"/>'

    cells = ""
    for number, line in enumerate(table, start=1):
        style = 1 if number == 1 else 0
        cells += f'<row r="{number}">'
        cells += "".join(xlsx_cell(f"{letter}{number}", value, style) for letter, value in zip(letters, line))
        cells += "</row>"

    sheet = (f'<worksheet {SHEET_NS}>'
             '<sheetViews><sheetView workbookViewId="0">'
             '<pane ySplit="1" topLeftCell="A2" state="frozen"/></sheetView></sheetViews>'
             f'<cols>{columns}</cols><sheetData>{cells}</sheetData></worksheet>')

    with zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED) as file:
        for name, content in XLSX_PARTS.items():
            file.writestr(name, XML_START + content)
        file.writestr("xl/worksheets/sheet1.xml", XML_START + sheet)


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
    rows, unfinished = summarize(participant_files, run_lists, logs)

    for write, out in ((write_csv, logs / "summary.csv"), (write_xlsx, logs / "summary.xlsx")):
        try:
            write(rows, out)
        except PermissionError:
            sys.exit(f"Could not write {out}. If it is open in Excel, close it and run this again.")

    print(f"{len(rows)} finished games written to {logs / 'summary.xlsx'} and summary.csv")
    print(f"{unfinished} participant files had no finished game and were left out")


if __name__ == "__main__":
    main()

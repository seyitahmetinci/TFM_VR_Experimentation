"""The ideal route of a run: the points from the start to the exit that the walked path is compared with.

Navigation builds a different maze every run, so the game writes the route into the log (the NAVIGATION_MAZE
event, field "ideal_path"). The old fixed mazes have it in a file instead (ideal_path_<map name>.json).
Every place that needs the route asks here, so both ways keep working.
"""
import json
from pathlib import Path


def ideal_path_points(df, map_name=""):
    """List of {"x": ..., "z": ...} points, or None when this run has no ideal route."""
    points = _points_from_log(df)
    if points:
        return points
    return _points_from_file(map_name)


def _points_from_log(df):
    if df is None or "event_name" not in df.columns or "event_value" not in df.columns:
        return None

    maze_events = df[df["event_name"] == "NAVIGATION_MAZE"]

    for value in maze_events["event_value"]:
        if isinstance(value, str):
            try:
                value = json.loads(value)
            except ValueError:
                continue

        points = _clean(value.get("ideal_path")) if isinstance(value, dict) else None
        if points:
            return points

    return None


def _points_from_file(map_name):
    ideal_file = Path(f"ideal_path_{map_name}.json") if map_name else Path("ideal_path.json")
    if not ideal_file.exists():
        ideal_file = Path("ideal_path.json")  # generic fallback
    if not ideal_file.exists():
        return None

    try:
        with open(ideal_file, "r", encoding="utf-8") as f:
            return _clean(json.load(f))
    except (OSError, ValueError):
        return None


def _clean(raw):
    """Keeps the points that have x and z; a route needs at least two of them."""
    if not isinstance(raw, list):
        return None

    points = [pt for pt in raw if isinstance(pt, dict) and "x" in pt and "z" in pt]
    return points if len(points) >= 2 else None

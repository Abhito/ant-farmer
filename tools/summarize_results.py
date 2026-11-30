"""Prints the evaluation tables from results/results.csv and saves them to results/summary.md.

Usage:
    python tools/summarize_results.py [results/results.csv]
"""

import csv
import math
import sys
from collections import defaultdict
from pathlib import Path

PROJECT = Path(__file__).resolve().parent.parent
OPPONENTS = ["Baseline", "Rush", "Economy", "Turtle", "Raider"]
ABLATION_OPPONENTS = ["Baseline", "Rush", "Economy"]
VARIANTS = ["Full", "Learning off", "Autonomous"]
MAP_TYPES = ["Open", "Caves", "Highlands", "Contested"]


def wilson(wins, n, z=1.96):
    """95% confidence interval for a win rate (Wilson score interval)."""
    if n == 0:
        return 0.0, 0.0
    p = wins / n
    center = (p + z * z / (2 * n)) / (1 + z * z / n)
    half = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n)
    return max(0.0, center - half), min(1.0, center + half)


def stats(rows):
    n = len(rows)
    wins = sum(r["winner"] == "strategist" for r in rows)
    draws = sum(r["winner"] == "draw" for r in rows)
    low, high = wilson(wins, n)
    return {
        "n": n,
        "wins": wins,
        "draws": draws,
        "losses": n - wins - draws,
        "rate": wins / n if n else 0.0,
        "low": low,
        "high": high,
        # Nest HP left: ours minus theirs, the first tiebreak and the clearest measure of how a match went.
        "margin": sum(float(r["strategist_nest_hp"]) - float(r["opponent_nest_hp"]) for r in rows) / n if n else 0.0,
        "seconds": sum(float(r["seconds"]) for r in rows) / n if n else 0.0,
        "time_limit": sum(r["end_reason"] == "time" for r in rows),
        "switches": sum(int(r["strategist_role_switches"]) for r in rows) / n if n else 0.0,
    }


def table(headers, lines):
    out = ["| " + " | ".join(headers) + " |", "|" + "---|" * len(headers)]
    out += ["| " + " | ".join(str(x) for x in line) + " |" for line in lines]
    return "\n".join(out)


def pct(x):
    return f"{100 * x:.0f}%"


def main():
    path = Path(sys.argv[1]) if len(sys.argv) > 1 else PROJECT / "results" / "results.csv"
    with open(path, newline="") as f:
        rows = list(csv.DictReader(f))

    main_rows = [r for r in rows if r["run"] == "main"]
    ablation_rows = [r for r in rows if r["run"] == "ablation"]
    sanity_rows = [r for r in rows if r["run"] == "sanity"]
    sections = [f"# Evaluation results\n\n{len(rows)} matches from `{path.name}`."]

    # Main run: one line per opponent.
    lines = []
    for opponent in OPPONENTS:
        s = stats([r for r in main_rows if r["opponent"] == opponent])
        lines.append([opponent, s["n"], f"{s['wins']}-{s['draws']}-{s['losses']}",
                      f"{pct(s['rate'])} ({pct(s['low'])}-{pct(s['high'])})", f"{s['margin']:+.1f}",
                      f"{s['seconds']:.0f} s", s["time_limit"], f"{s['switches']:.1f}"])
    sections.append("## Main run (seeds 1001-1080, both sides)\n\n" + table(
        ["Opponent", "Matches", "W-D-L", "Win rate (95% CI)", "Avg nest HP margin", "Avg length", "Hit time limit",
         "Role switches"], lines))

    lines = []
    for map_type in MAP_TYPES:
        s = stats([r for r in main_rows if r["map_type"] == map_type])
        lines.append([map_type, s["n"], f"{s['wins']}-{s['draws']}-{s['losses']}",
                      f"{pct(s['rate'])} ({pct(s['low'])}-{pct(s['high'])})", f"{s['margin']:+.1f}"])
    sections.append("## Results by map type (main run)\n\n" + table(
        ["Map type", "Matches", "W-D-L", "Win rate (95% CI)", "Avg nest HP margin"], lines))

    # Side check: the Commander should do about as well from either side.
    lines = []
    for side in ["red", "blue"]:
        s = stats([r for r in main_rows if r["strategist_side"] == side])
        lines.append([side, s["n"], pct(s["rate"])])
    sections.append("## Side check (main run)\n\n" + table(["Commander side", "Matches", "Win rate"], lines))

    # Pile size breakdown, the factor that decided the hardest matchup in testing.
    lines = []
    for opponent in OPPONENTS:
        by_size = defaultdict(list)
        for r in main_rows:
            if r["opponent"] == opponent:
                by_size[r["pile_size"]].append(r)
        cells = []
        for size in ["3", "4", "5", "6"]:
            s = stats(by_size[size])
            cells.append(f"{s['wins']}/{s['n']}")
        lines.append([opponent] + cells)
    sections.append("## Wins by pile size (main run)\n\n" + table(
        ["Opponent", "Piles of 3", "Piles of 4", "Piles of 5", "Piles of 6"], lines))

    # Ablations, compared with the full Commander on the same seeds (1001-1040).
    lines = []
    for opponent in ABLATION_OPPONENTS:
        for variant in VARIANTS:
            if variant == "Full":
                group = [r for r in main_rows if r["opponent"] == opponent and int(r["seed"]) <= 1040]
            else:
                group = [r for r in ablation_rows if r["opponent"] == opponent and r["variant"] == variant]
            s = stats(group)
            lines.append([opponent, variant, s["n"], f"{s['wins']}-{s['draws']}-{s['losses']}",
                          f"{pct(s['rate'])} ({pct(s['low'])}-{pct(s['high'])})", f"{s['margin']:+.1f}",
                          f"{s['switches']:.1f}"])
    sections.append("## Ablations (seeds 1001-1040, both sides)\n\n" + table(
        ["Opponent", "Commander", "Matches", "W-D-L", "Win rate (95% CI)", "Avg nest HP margin", "Role switches"],
        lines))

    # Sanity: identical AIs should split about evenly. Both sides run the same controller with the same seed,
    # so the red-side and blue-side rows of a map are the same game; count each game once, from its red-side row.
    games = [r for r in sanity_rows if r["strategist_side"] == "red"]
    red = sum(r["winner"] == "strategist" for r in games)
    draws = sum(r["winner"] == "draw" for r in games)
    blue = len(games) - red - draws
    sections.append("## Sanity: Commander vs. Commander\n\n" + table(
        ["Games", "Red wins", "Blue wins", "Draws"], [[len(games), red, blue, draws]]))

    match_lines = [
        [r["index"], r["run"], r["variant"], r["opponent"], r["seed"], r["map_type"], r["map_seed"],
         r["strategist_side"], r["winner"]]
        for r in rows
    ]
    sections.append("## Match details\n\n" + table(
        ["Index", "Run", "Variant", "Opponent", "Match seed", "Map type", "Map seed", "Strategist side", "Winner"],
        match_lines))

    report = "\n\n".join(sections) + "\n"
    print(report)
    out = path.parent / "summary.md"
    out.write_text(report)
    print(f"Saved {out}")


if __name__ == "__main__":
    main()

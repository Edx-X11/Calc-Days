"""Writes spec/count-vectors.json from the Python package: facts, gaps, countdowns and year progress for many
dates. The website's tests check its own answers against this file. Run after changing edx_days/count.py."""
import json
import random
import sys
from datetime import date, timedelta
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT))
from edx_days import between, facts, until, year_progress  # noqa: E402

rng = random.Random(1836)
days = [date(1, 1, 1), date(1600, 2, 29), date(1900, 2, 28), date(2000, 2, 29), date(2020, 5, 5), date(2026, 12, 14),
        date(2026, 12, 28), date(2027, 1, 1), date(2027, 1, 3), date(2028, 12, 31), date(9999, 12, 31)]
days += [date(1970, 1, 1) + timedelta(days=rng.randrange(0, 40000)) for _ in range(120)]
out = {
    "facts": [facts(d) for d in days],
    "between": [],
    "until": [],
    "progress": [year_progress(d) for d in days if d.year < 9999],
}
for _ in range(120):
    a, b = rng.choice(days), rng.choice(days)
    out["between"].append({"from": a.isoformat(), "to": b.isoformat(), **between(a, b)})
for _ in range(80):
    a, t = rng.choice(days), rng.choice(days[1:-1])
    for yearly in (False, True):
        out["until"].append({"what": a.isoformat(), "today": t.isoformat(), "yearly": yearly, **until(a, t, yearly)})
(ROOT / "spec" / "count-vectors.json").write_text(json.dumps(out, indent=1) + "\n")
print(len(out["facts"]), "facts,", len(out["between"]), "gaps,", len(out["until"]), "countdowns")

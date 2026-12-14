"""Writes reference answers for the VRChat package's C# from the Python package (edx_days) and a plain Python
season check. CI runs this and fails if the files changed."""
import os
import sys
from datetime import date, timedelta

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, ROOT)
from edx_days.parse import easter  # noqa: E402

with open(os.path.join(HERE, "vectors", "easter.tsv"), "w", encoding="utf-8", newline="\n") as f:
    f.write("# Year and Easter Sunday, from edx_days.parse.easter.\n")
    for y in range(1583, 3001):
        f.write("%d\t%s\n" % (y, easter(y).isoformat()))


def in_season(d, around_easter, fm, fd, tm, td, before, after):
    if around_easter:
        return any(easter(y) - timedelta(days=before) <= d <= easter(y) + timedelta(days=after) for y in (d.year, d.year + 1))
    md, a, b = d.month * 100 + d.day, fm * 100 + fd, tm * 100 + td
    return a <= md <= b if a <= b else (md >= a or md <= b)


seasons = [(False, 12, 1, 1, 6, 0, 0), (False, 10, 25, 11, 1, 0, 0), (False, 3, 1, 3, 1, 0, 0), (False, 2, 29, 3, 1, 0, 0),
           (True, 0, 0, 0, 0, 2, 1), (True, 0, 0, 0, 0, 0, 0), (True, 0, 0, 0, 0, 46, 0), (False, 1, 1, 12, 31, 0, 0)]
with open(os.path.join(HERE, "vectors", "seasons.tsv"), "w", encoding="utf-8", newline="\n") as f:
    f.write("# Date, then for each season (see make_vectors.py) 1 if the date is in it, else 0.\n")
    d = date(2023, 12, 20)
    while d <= date(2029, 1, 10):
        f.write(d.isoformat() + "\t" + "".join("1" if in_season(d, *s) else "0" for s in seasons) + "\n")
        d += timedelta(days=1)
print("vectors written")

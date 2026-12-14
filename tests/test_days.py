import json
import subprocess
import sys
import unittest
from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT))

from edx_days import between, easter, facts, parse_date, until, year_progress  # noqa: E402


class Parse(unittest.TestCase):
    def test_vectors(self):
        n = 0
        for line in (ROOT / "spec" / "parse-vectors.tsv").read_text(encoding="utf-8").splitlines():
            if not line or line.startswith("#"):
                continue
            text, today, want = line.split("\t")
            got = parse_date(text, date.fromisoformat(today))
            self.assertEqual(want, got.isoformat() if got else "none", text)
            n += 1
        self.assertGreater(n, 50)

    def test_easter_known_years(self):
        known = {2019: (4, 21), 2024: (3, 31), 2025: (4, 20), 2026: (4, 5), 2027: (3, 28), 2038: (4, 25), 1818: (3, 22)}
        for y, (m, d) in known.items():
            self.assertEqual(date(y, m, d), easter(y), y)


class Count(unittest.TestCase):
    def test_facts(self):
        f = facts(date(2020, 5, 5))
        self.assertEqual((f["day_of_year"], f["days_before"], f["days_after"], f["leap_year"], f["weekday"]), (126, 125, 240, True, "Tuesday"))
        self.assertEqual(facts(date(2026, 12, 28))["iso_week"], 53)
        self.assertEqual(facts(date(2027, 1, 1))["iso_week_year"], 2026)
        self.assertEqual(facts(date(2026, 12, 31))["percent_of_year"], 100.0)

    def test_between(self):
        self.assertEqual(between(date(2026, 1, 1), date(2026, 1, 8)), {"days": 7, "weeks": 1, "and_days": 0, "weekdays": 5})
        self.assertEqual(between(date(2026, 12, 18), date(2026, 12, 21))["weekdays"], 1)  # Fri to Mon: just the Friday
        self.assertEqual(between(date(2026, 1, 8), date(2026, 1, 1))["days"], -7)
        self.assertEqual(between(date(2026, 1, 1), date(2026, 1, 1))["days"], 0)

    def test_until(self):
        today = date(2026, 12, 27)
        self.assertEqual(until(date(2026, 12, 25), today), {"date": "2026-12-25", "days": -2})
        self.assertEqual(until(date(2026, 12, 25), today, yearly=True)["date"], "2027-12-25")
        self.assertEqual(until(date(2024, 2, 29), date(2026, 3, 1), yearly=True)["date"], "2027-02-28")
        self.assertEqual(until(date(2024, 2, 29), date(2027, 3, 1), yearly=True)["date"], "2028-02-29")

    def test_progress(self):
        self.assertEqual(year_progress(date(2026, 12, 14)), {"year": 2026, "day": 348, "days_in_year": 365, "percent": 95.3, "days_left": 17})


class Command(unittest.TestCase):
    def run_days(self, *args):
        r = subprocess.run([sys.executable, "-m", "edx_days", *args, "--today", "2026-12-14"], cwd=ROOT, capture_output=True, text=True)
        return r.returncode, r.stdout, r.stderr

    def test_commands(self):
        code, out, _ = self.run_days("until", "christmas")
        self.assertEqual((code, out.strip()), (0, "11 days until Friday 25 December 2026."))
        code, out, _ = self.run_days("between", "1", "jan", "2026", "and", "8", "jan", "2026", "--json")
        self.assertEqual(json.loads(out)["weekdays"], 5)
        code, out, _ = self.run_days("progress", "--json")
        self.assertEqual(json.loads(out)["percent"], 95.3)
        code, out, _ = self.run_days("next", "friday", "--json")
        self.assertEqual(json.loads(out)["date"], "2026-12-18")
        code, _, err = self.run_days("31", "feb")
        self.assertNotEqual(code, 0)
        self.assertIn("Couldn't read", err)
        code, out, _ = self.run_days("until", "5", "may")
        self.assertIn("142 days until Wednesday 5 May 2027", out)


if __name__ == "__main__":
    unittest.main()

"""The days command.

    days                          ask for a date
    days 5 May 2020               all about a date
    days until christmas          countdown (to the next one if it has passed this year)
    days between 1 jan and 25 dec
    days progress                 how far through the year we are
"""
import argparse
import json
import sys
from datetime import date

from . import __version__
from .count import between, facts, until, year_progress
from .parse import NAMED_DAYS, parse_date

ROSE, DIM, GREEN, BOLD, RESET = "\033[38;2;231;163;173m", "\033[38;2;158;140;153m", "\033[38;2;143;214;165m", "\033[1m", "\033[0m"


def plural(n, word):
    return f"{n} {word}{'' if n == 1 else 's'}"


def has_year(text, today):
    """True if the text names its year: it reads the same whatever year it is now."""
    later = today.replace(year=today.year + 4, day=min(today.day, 28))
    return parse_date(text, today) == parse_date(text, later) and parse_date(text, today) is not None


def paint(text, colour, on):
    return f"{colour}{text}{RESET}" if on else text


def bar(percent, width=30, on=True):
    full = round(width * percent / 100)
    return paint("█" * full, ROSE, on) + paint("░" * (width - full), DIM, on)


def describe(when, today, on):
    f = facts(when)
    lines = [
        paint(f"{when:%A %-d %B %Y}", BOLD, on) if sys.platform != "win32" else paint(f"{when:%A} {when.day} {when:%B %Y}", BOLD, on),
        f"Day {f['day_of_year']} of {f['days_in_year']}: {f['days_before']} days before it, {f['days_after']} after.",
        f"{when.year} is {'a leap year' if f['leap_year'] else 'not a leap year'}. Week {f['iso_week']}, quarter {f['quarter']}.",
        bar(f["percent_of_year"], on=on) + f" {f['percent_of_year']}% through the year",
    ]
    gap = (when - today).days
    if gap:
        lines.append(paint(f"{abs(gap)} day{'s' if abs(gap) != 1 else ''} {'from now' if gap > 0 else 'ago'}.", GREEN, on))
    else:
        lines.append(paint("That's today.", GREEN, on))
    return "\n".join(lines)


def read(words, today):
    text = " ".join(words)
    when = parse_date(text, today)
    if when is None:
        raise SystemExit(f"Couldn't read \"{text}\" as a real date. Try 5 May 2020, next friday or christmas.")
    return when


def _console():
    """Make the terminal safe to print to, and say whether it shows colours. Old consoles (Windows 7 and 8, or output
    sent to a file on Windows) can't show every symbol, so those print as '?' rather than crashing; Windows consoles
    that can't understand colour codes get none."""
    for stream in (sys.stdout, sys.stderr):
        try:
            "\u2588\u2591\u2680\u25cf\u2013".encode(stream.encoding or "ascii")
        except (UnicodeEncodeError, LookupError):
            try:
                stream.reconfigure(errors="replace")
            except (AttributeError, ValueError):
                pass
    if sys.platform != "win32":
        return True
    try:
        import ctypes
        k = ctypes.windll.kernel32
        h = k.GetStdHandle(-11)
        mode = ctypes.c_uint32()
        return bool(k.GetConsoleMode(h, ctypes.byref(mode)) and k.SetConsoleMode(h, mode.value | 0x0004))
    except (AttributeError, OSError):
        return False


def main(argv=None):
    p = argparse.ArgumentParser(prog="days", description="Read a date written any way, and count the days around it.")
    p.add_argument("words", nargs="*", help="a date, or: until <date> | between <date> and <date> | progress")
    p.add_argument("--json", action="store_true", help="print JSON")
    p.add_argument("--today", help="pretend today is this date (YYYY-MM-DD)")
    p.add_argument("--plain", action="store_true", help="no colours")
    p.add_argument("--version", action="version", version=f"EDX Days {__version__}")
    a = p.parse_args(argv)
    today = date.fromisoformat(a.today) if a.today else date.today()
    on = _console() and not a.plain and not a.json and sys.stdout.isatty()
    words = [w for w in a.words]

    if not words:
        print("EDX Days: type a date any way you like (5 May 2020, the 5th of May twenty twenty, next friday, christmas).")
        while True:
            try:
                text = input("Date: ").strip()
            except (EOFError, KeyboardInterrupt):
                print()
                return 0
            if text:
                when = parse_date(text, today)
                if when:
                    print(describe(when, today, on))
                    return 0
                print("Couldn't read that as a real date. Try something like 5 May 2020.")

    cmd = words[0].lower()
    if cmd == "progress":
        y = year_progress(today)
        if a.json:
            print(json.dumps(y))
        else:
            print(f"{y['year']}: {bar(y['percent'], on=on)} {y['percent']}%")
            print(f"Day {y['day']} of {y['days_in_year']}, {y['days_left']} days left.")
        return 0
    if cmd == "until":
        text = " ".join(words[1:])
        when = read(words[1:], today)
        # no year given ("christmas", "5 may") and it's passed: count to the next one
        u = until(when, today, yearly=when < today and not has_year(text, today))
        if a.json:
            print(json.dumps(u))
        else:
            d = u["days"]
            print(f"{abs(d)} day{'s' if abs(d) != 1 else ''} {'until' if d >= 0 else 'since'} {date.fromisoformat(u['date']):%A} {date.fromisoformat(u['date']).day} {date.fromisoformat(u['date']):%B %Y}.")
        return 0
    if cmd == "between":
        rest = words[1:]
        lower = [w.lower() for w in rest]
        if "and" not in lower and "to" not in lower:
            raise SystemExit('Say it like: days between 1 jan 2026 and 25 dec 2026')
        cut = lower.index("and") if "and" in lower else lower.index("to")
        x, y = read(rest[:cut], today), read(rest[cut + 1:], today)
        b = between(x, y)
        if a.json:
            print(json.dumps({"from": x.isoformat(), "to": y.isoformat(), **b}))
        else:
            print(f"{plural(abs(b['days']), 'day')} ({plural(b['weeks'], 'week')} and {plural(b['and_days'], 'day')}), {plural(abs(b['weekdays']), 'weekday')}.")
        return 0
    when = read(words, today)
    print(json.dumps(facts(when)) if a.json else describe(when, today, on))
    return 0


if __name__ == "__main__":
    sys.exit(main())

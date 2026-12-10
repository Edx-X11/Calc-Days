"""Calculate how many days have passed in a year, counting leap years.

Accepts dates like:  5/5/2020   5 May 2020   May 5th 2020   the 5th of May twenty twenty
(numbers-only dates are read as day/month/year)
"""
import calendar
import re
from datetime import date

MONTHS = {name.lower(): i for i, name in enumerate(calendar.month_name) if name}
MONTHS.update({name.lower(): i for i, name in enumerate(calendar.month_abbr) if name})
MONTHS["sept"] = 9

UNITS = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
         "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
TENS = {"twenty": 20, "thirty": 30, "forty": 40, "fifty": 50, "sixty": 60, "seventy": 70, "eighty": 80, "ninety": 90}
ORDINALS = {"first": 1, "second": 2, "third": 3, "fourth": 4, "fifth": 5, "sixth": 6, "seventh": 7, "eighth": 8,
            "ninth": 9, "tenth": 10, "eleventh": 11, "twelfth": 12, "thirteenth": 13, "fourteenth": 14,
            "fifteenth": 15, "sixteenth": 16, "seventeenth": 17, "eighteenth": 18, "nineteenth": 19,
            "twentieth": 20, "thirtieth": 30}
WORDS = {w: i for i, w in enumerate(UNITS)} | TENS | ORDINALS | {"oh": 0}


def small_number(tokens):
    """Read one number below 100 from the start of tokens: '5', '5th', 'five', 'twenty', 'twenty first'.
    Returns (value, tokens used) or (None, 0)."""
    if not tokens:
        return None, 0
    t = tokens[0]
    m = re.fullmatch(r"(\d+)(st|nd|rd|th)?", t)
    if m:
        return int(m.group(1)), 1
    if t in TENS and len(tokens) > 1 and tokens[1] in WORDS and WORDS[tokens[1]] < 10 and tokens[1] != "oh":
        return TENS[t] + WORDS[tokens[1]], 2
    if t in WORDS:
        return WORDS[t], 1
    return None, 0


def year_from(tokens):
    """'2020', 'twenty twenty', 'nineteen ninety nine', 'two thousand and four', 'twenty oh five'."""
    tokens = [t for t in tokens if t != "and"]
    if len(tokens) == 1 and tokens[0].isdigit():
        return int(tokens[0])
    if "thousand" in tokens:
        i = tokens.index("thousand")
        thousands, used = small_number(tokens[:i])
        rest = tokens[i + 1:]
        if thousands is None or used != i:
            return None
        if not rest:
            return thousands * 1000
        tail, used = small_number(rest)
        return thousands * 1000 + tail if tail is not None and used == len(rest) else None
    chunks, i = [], 0
    while i < len(tokens):
        value, used = small_number(tokens[i:])
        if value is None:
            return None
        chunks.append(value)
        i += used
    if len(chunks) == 2:              # twenty twenty, nineteen ninety nine
        return chunks[0] * 100 + chunks[1]
    if len(chunks) == 3 and chunks[1] == 0 and tokens.count("oh") == 1:   # twenty oh five
        return chunks[0] * 100 + chunks[2]
    return None


def parse_date(text):
    tokens = re.sub(r"[/,.\-]", " ", text.lower()).split()
    tokens = [t for t in tokens if t not in ("the", "of", "on")]
    month_pos = next((i for i, t in enumerate(tokens) if t in MONTHS), None)

    if month_pos is None:                         # 5 5 2020  (day month year)
        if len(tokens) == 3 and all(t.isdigit() for t in tokens):
            day, month, year = map(int, tokens)
        else:
            return None
    else:
        month = MONTHS[tokens[month_pos]]
        before, after = tokens[:month_pos], tokens[month_pos + 1:]
        if before:                                # 5th May 2020
            day, used = small_number(before)
            if used != len(before):
                return None
            year = year_from(after)
        else:                                     # May 5th 2020
            day, used = small_number(after)
            year = year_from(after[used:])
        if day is None or year is None:
            return None
    try:
        return date(year, month, day)
    except ValueError:
        return None


def main():
    print("Calculate Days in a Year")
    print("Enter a date, e.g. 5/5/2020, 5 May 2020 or the 5th of May twenty twenty")
    while True:
        try:
            text = input("Date: ").strip()
        except (EOFError, KeyboardInterrupt):
            print()
            return
        if not text:
            continue
        when = parse_date(text)
        if when is None:
            print("Sorry, I couldn't read that as a real date. Try something like 5 May 2020.")
            continue
        break

    day_number = when.timetuple().tm_yday
    total = 366 if calendar.isleap(when.year) else 365
    print(f"\n{when:%A %d %B %Y} is day {day_number} of {when.year}.")
    print(f"{day_number - 1} days have passed before it, and {total - day_number} days are left after it.")
    print(f"{when.year} is {'a leap year' if total == 366 else 'not a leap year'} ({total} days).")


if __name__ == "__main__":
    main()

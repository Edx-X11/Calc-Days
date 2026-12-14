"""Read dates the way people write and say them.

    5/5/2020   5 May 2020   May 5th 2020   the 5th of May twenty twenty   2020-05-05
    today   tomorrow   yesterday   in 3 weeks   10 days ago   next friday   last monday
    christmas   hogmanay   burns night   easter 2027   5 May (this year)

Numbers-only dates are day/month/year, as in the UK. The website (site/static/days.js) reads dates the same way,
checked against spec/parse-vectors.tsv.
"""
import calendar
import re
from datetime import date, timedelta

MONTHS = {name.lower(): i for i, name in enumerate(calendar.month_name) if name}
MONTHS.update({name.lower(): i for i, name in enumerate(calendar.month_abbr) if name})
MONTHS["sept"] = 9

WEEKDAYS = {name.lower(): i for i, name in enumerate(calendar.day_name)}
WEEKDAYS.update({name.lower(): i for i, name in enumerate(calendar.day_abbr)})
WEEKDAYS.update({"tues": 1, "weds": 2, "thur": 3, "thurs": 3})

UNITS = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
         "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
TENS = {"twenty": 20, "thirty": 30, "forty": 40, "fifty": 50, "sixty": 60, "seventy": 70, "eighty": 80, "ninety": 90}
ORDINALS = {"first": 1, "second": 2, "third": 3, "fourth": 4, "fifth": 5, "sixth": 6, "seventh": 7, "eighth": 8,
            "ninth": 9, "tenth": 10, "eleventh": 11, "twelfth": 12, "thirteenth": 13, "fourteenth": 14,
            "fifteenth": 15, "sixteenth": 16, "seventeenth": 17, "eighteenth": 18, "nineteenth": 19,
            "twentieth": 20, "thirtieth": 30}
WORDS = {**{w: i for i, w in enumerate(UNITS)}, **TENS, **ORDINALS, "oh": 0, "a": 1, "an": 1}   # not dict | dict: the terminal edition runs on Python 3.8 (Windows 7)

# Days with a fixed date, by name: (month, day). Easter moves, so it's worked out.
NAMED_DAYS = {
    "new year": (1, 1), "new years day": (1, 1), "new year's day": (1, 1),
    "burns night": (1, 25), "valentines day": (2, 14), "valentine's day": (2, 14), "valentines": (2, 14),
    "st patricks day": (3, 17), "st patrick's day": (3, 17), "halloween": (10, 31),
    "bonfire night": (11, 5), "guy fawkes night": (11, 5), "st andrews day": (11, 30), "st andrew's day": (11, 30),
    "christmas eve": (12, 24), "christmas": (12, 25), "christmas day": (12, 25), "xmas": (12, 25),
    "boxing day": (12, 26), "hogmanay": (12, 31), "new years eve": (12, 31), "new year's eve": (12, 31),
}
UNIT_DAYS = {"day": 1, "days": 1, "week": 7, "weeks": 7, "fortnight": 14, "fortnights": 14}


def easter(year):
    """Easter Sunday (Western churches), by the Gregorian computus."""
    a, b, c = year % 19, year // 100, year % 100
    d, e = b // 4, b % 4
    f = (b + 8) // 25
    g = (b - f + 1) // 3
    h = (19 * a + b - d - g + 15) % 30
    i, k = c // 4, c % 4
    l = (32 + 2 * e + 2 * i - h - k) % 7
    m = (a + 11 * h + 22 * l) // 451
    month = (h + l - 7 * m + 114) // 31
    day = (h + l - 7 * m + 114) % 31 + 1
    return date(year, month, day)


def small_number(tokens):
    """One number below 100 from the start of tokens: '5', '5th', 'five', 'twenty', 'twenty first'. (value, used)."""
    if not tokens:
        return None, 0
    t = tokens[0]
    m = re.fullmatch(r"(\d+)(st|nd|rd|th)?", t)
    if m:
        return int(m.group(1)), 1
    if t in TENS and len(tokens) > 1 and tokens[1] in WORDS and 0 < WORDS[tokens[1]] < 10 and tokens[1] not in ("oh", "a", "an"):
        return TENS[t] + WORDS[tokens[1]], 2
    if t in WORDS and t not in ("a", "an"):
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
    if len(chunks) == 2:
        return chunks[0] * 100 + chunks[1]
    if len(chunks) == 3 and chunks[1] == 0 and tokens.count("oh") == 1:
        return chunks[0] * 100 + chunks[2]
    return None


def _safe(year, month, day):
    try:
        return date(year, month, day)
    except ValueError:
        return None


def _relative(tokens, today):
    """today, tomorrow, yesterday, in N days/weeks, N weeks ago, next/last/this friday."""
    words = " ".join(tokens)
    if words in ("today", "now"):
        return today
    if words == "tomorrow":
        return today + timedelta(days=1)
    if words == "yesterday":
        return today - timedelta(days=1)
    if words in ("day after tomorrow", "the day after tomorrow"):
        return today + timedelta(days=2)
    if words in ("day before yesterday", "the day before yesterday"):
        return today - timedelta(days=2)
    sign, body = 0, tokens
    if tokens and tokens[0] == "in":
        sign, body = 1, tokens[1:]
    elif tokens and tokens[-1] == "ago":
        sign, body = -1, tokens[:-1]
    elif len(tokens) >= 2 and tokens[-2:] == ["from", "now"]:
        sign, body = 1, tokens[:-2]
    if sign and body and body[-1] in UNIT_DAYS:
        if len(body) == 1:
            n, used = 1, 0
        elif len(body) == 2 and body[0] in ("a", "an"):
            n, used = 1, 1
        else:
            n, used = small_number(body[:-1])
        if n is not None and used == len(body) - 1:
            return today + timedelta(days=sign * n * UNIT_DAYS[body[-1]])
    if len(tokens) == 2 and tokens[0] in ("next", "last", "this") and tokens[1] in WEEKDAYS:
        want = WEEKDAYS[tokens[1]]
        ahead = (want - today.weekday()) % 7
        if tokens[0] == "next":
            return today + timedelta(days=ahead or 7)
        if tokens[0] == "last":
            return today - timedelta(days=(today.weekday() - want) % 7 or 7)
        return today + timedelta(days=ahead)
    if len(tokens) == 1 and tokens[0] in WEEKDAYS:
        return today + timedelta(days=(WEEKDAYS[tokens[0]] - today.weekday()) % 7)
    return None


def parse_date(text, today=None):
    """A date from text, or None. today (a date) is used for 'tomorrow', 'next friday' and dates with no year."""
    today = today or date.today()
    clean = text.lower().replace("’", "'").strip()
    if not clean:
        return None
    iso = re.fullmatch(r"(\d{4})-(\d{1,2})-(\d{1,2})", clean)
    if iso:
        return _safe(int(iso.group(1)), int(iso.group(2)), int(iso.group(3)))

    tokens = re.sub(r"[/,.\-]", " ", clean).split()
    rel = _relative(tokens, today)
    if rel:
        return rel

    # named days: "christmas", "christmas 2027", "burns night twenty twenty six", "easter"
    phrase = " ".join(t for t in tokens if t != "the")
    for name in sorted(NAMED_DAYS, key=len, reverse=True):
        key = name.replace("'", "")
        for candidate in (name, key):
            if phrase == candidate or phrase.startswith(candidate + " "):
                rest = phrase[len(candidate):].split()
                year = year_from(rest) if rest else today.year
                return _safe(year, *NAMED_DAYS[name]) if year else None
    if phrase == "easter" or phrase.startswith("easter "):
        rest = phrase.split()[1:]
        year = year_from([t for t in rest if t != "sunday"]) if [t for t in rest if t != "sunday"] else today.year
        return easter(year) if year else None

    tokens = [t for t in tokens if t not in ("the", "of", "on")]
    if tokens and tokens[0] in WEEKDAYS:              # "monday 5 may 2020": the weekday is just said, not checked
        tokens = tokens[1:]
    month_pos = next((i for i, t in enumerate(tokens) if t in MONTHS), None)

    if month_pos is None:                             # 5 5 2020  (day month year), or 5 5 (this year)
        if len(tokens) in (2, 3) and all(t.isdigit() for t in tokens):
            day, month = int(tokens[0]), int(tokens[1])
            year = int(tokens[2]) if len(tokens) == 3 else today.year
            if len(tokens) == 3 and len(tokens[2]) == 2:
                year += 2000                           # 5/5/20 is 2020
            return _safe(year, month, day)
        return None
    month = MONTHS[tokens[month_pos]]
    before, after = tokens[:month_pos], tokens[month_pos + 1:]
    if before:                                        # 5th May 2020
        day, used = small_number(before)
        if used != len(before):
            return None
        year = year_from(after) if after else today.year
    else:                                             # May 5th 2020
        day, used = small_number(after)
        if day is None:
            return None
        year = year_from(after[used:]) if after[used:] else today.year
    if day is None or year is None:
        return None
    return _safe(year, month, day)

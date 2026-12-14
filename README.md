<p align="center"><img src="docs/days-icon.png" alt="EDX Days icon" width="96"></p>

<h1 align="center">EDX Days</h1>

<p align="center">Type a date the way you'd say it, like <i>the 5th of May twenty twenty</i>, <i>next friday</i> or <i>Burns Night</i>, and count the days around it.<br>
A website, and a Python package and <code>days</code> command with no dependencies. Themed with <a href="https://github.com/Edx-X11/E_DX-Rose">E_DX Rose</a>.</p>

<p align="center">
<a href="https://github.com/Edx-X11/EDX-Days/actions/workflows/ci.yml"><img alt="Build" src="https://img.shields.io/github/actions/workflow/status/Edx-X11/EDX-Days/ci.yml?branch=main&style=for-the-badge&labelColor=160c12&color=8fd6a5&label=build"></a>
<a href="https://days.etworks.xyz/"><img alt="Website" src="https://img.shields.io/badge/website-days.etworks.xyz-e7a3ad?style=for-the-badge&labelColor=160c12"></a>
<a href="https://github.com/Edx-X11/EDX-Days/wiki"><img alt="Wiki" src="https://img.shields.io/badge/wiki-read%20me-f3c1c9?style=for-the-badge&labelColor=160c12"></a>
</p>

![EDX Days: the year ring and the date reader](docs/screenshot.png)

## Download

**[Get the latest release](https://github.com/Edx-X11/EDX-Days/releases/latest)**: apps for Windows, macOS and Linux (AppImage, .deb, .rpm, Flatpak, Snap), plus terminal editions that run as far back as Windows 7. See the wiki's [Apps](https://github.com/Edx-X11/EDX-Days/wiki/Apps) page for which file to pick.

## What it reads

| You type | It means |
| --- | --- |
| `5/5/2020`, `05-05-20`, `2020-05-05` | 5 May 2020 (numbers are day/month/year) |
| `May 5th 2020`, `the 5th of May twenty twenty` | 5 May 2020 |
| `twenty first of March nineteen ninety nine` | 21 March 1999 |
| `today`, `tomorrow`, `the day after tomorrow` | as it says |
| `in three weeks`, `in a fortnight`, `10 days ago`, `2 weeks from now` | counted from today |
| `next friday`, `last monday`, `this sunday` | the weekday |
| `christmas`, `hogmanay 2027`, `burns night`, `easter` | named days, with Easter worked out for any year |
| `5 May` | this year's |

## What it tells you

- **Any date:** weekday, day of the year, days before and after it, ISO week, quarter, leap year, how far through its year it is, and how long from today.
- **Between two dates:** days, weeks and days, and weekdays (Monday to Friday).
- **Countdowns:** days until dates that matter; ones with no year count to the next time round.
- **The year so far:** a ring showing how much of this year is done, with your countdowns on it.

## The `days` command

```sh
pip install git+https://github.com/Edx-X11/EDX-Days
```

```text
$ days the 5th of May twenty twenty
Tuesday 5 May 2020
Day 126 of 366: 125 days before it, 240 after.
2020 is a leap year. Week 19, quarter 2.
██████████░░░░░░░░░░░░░░░░░░░░ 34.4% through the year
$ days until christmas
$ days between 1 jan 2026 and 25 dec 2026
358 days (51 weeks and 1 day), 256 weekdays.
$ days progress
$ days next friday --json
```

With no arguments it asks for a date, as the original script did. `python3 main.py …` still works without installing. Python 3.10 or newer, nothing else needed.

## The Python package

```python
from datetime import date
from edx_days import parse_date, facts, between, until, year_progress, easter

parse_date("the 5th of May twenty twenty")          # date(2020, 5, 5)
parse_date("next friday", today=date(2026, 12, 14))  # date(2026, 12, 18)
facts(date(2020, 5, 5))["day_of_year"]               # 126
between(date(2026, 1, 1), date(2026, 12, 25))        # {'days': 358, 'weeks': 51, 'and_days': 1, 'weekdays': 256}
easter(2027)                                          # date(2027, 3, 28)
```

## One reader, two languages

The website's `site/static/days.js` is a line-by-line twin of the Python package. CI checks both against the same files: `spec/parse-vectors.tsv` (what each phrase means) and `spec/count-vectors.json` (facts, gaps and countdowns for hundreds of dates, written by the Python package).

## In VRChat

**EDX Days for VRChat** (VCC listing `https://days.etworks.xyz/vpm.json`, built from [`vrchat/`](vrchat)): a Days Board with a year ring and countdowns you choose, **EDX Seasonal** to switch objects on by date (Christmas decorations, Halloween pumpkins, Easter eggs), and `EDXDays` date maths for your own scripts (`using RBI.Days;`). Each player's own clock is used. Every push checks the C# against `spec/count-vectors.json`, Easter from 1583 to 3000 and .NET's calendar. See [the wiki](https://github.com/Edx-X11/EDX-Days/wiki/VRChat).

## Releases

Releases happen on their own when a new version reaches `main`. Bumping the version in `pyproject.toml` (with its `CHANGELOG.md` entry) publishes the wheel and source package. Bumping a VRChat package's version publishes its VCC zip and .unitypackage. Both appear on the [Releases page](https://github.com/Edx-X11/EDX-Days/releases).

## Licence

MIT. Made by [Maddie/Matta (E_DX)](https://maddie.etworks.xyz/).

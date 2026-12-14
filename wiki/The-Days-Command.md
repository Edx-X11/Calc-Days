# The days command

Install with `pip install git+https://github.com/Edx-X11/Calc-Days`, or run `python3 main.py` in the folder.

| Command | Gives |
| --- | --- |
| `days` | Asks for a date. |
| `days <date>` | Weekday, day of the year, days before and after, leap year, week, quarter, a year bar and how far from today. |
| `days until <date>` | Days until it. With no year and already passed, counts to the next one. |
| `days between <date> and <date>` | Days, weeks and days, and weekdays. `to` works instead of `and`. |
| `days progress` | How far through this year we are. |

Options: `--json` for machine-readable output, `--plain` for no colours, `--today YYYY-MM-DD` to pretend it's another day, `--version`.

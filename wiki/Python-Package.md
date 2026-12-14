# Python package

`edx_days`, Python 3.10 or newer, no dependencies.

| Function | Returns |
| --- | --- |
| `parse_date(text, today=None)` | A `date`, or `None` if it can't be read or isn't real. `today` is used for relative dates and dates with no year. |
| `facts(date)` | A dict: `weekday`, `day_of_year`, `days_before`, `days_after`, `days_in_year`, `leap_year`, `iso_week`, `iso_week_year`, `quarter`, `days_in_month`, `percent_of_year`. |
| `between(a, b)` | `days` (negative if b is earlier), `weeks`, `and_days`, `weekdays` (Monday to Friday, counting a but not b). |
| `until(date, today, yearly=False)` | `date` and `days`. With `yearly`, a date that's passed counts to its next anniversary (29 February goes to the 28th in other years). |
| `year_progress(today)` | `year`, `day`, `days_in_year`, `percent`, `days_left`. |
| `easter(year)` | Easter Sunday. |

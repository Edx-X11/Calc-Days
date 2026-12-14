"""Counting days: where a date sits in its year, the gap between two dates, and countdowns."""
import calendar
from datetime import date, timedelta


def facts(when):
    """Everything worth knowing about one date."""
    total = 366 if calendar.isleap(when.year) else 365
    day = when.timetuple().tm_yday
    iso_year, iso_week, _ = when.isocalendar()
    return {
        "date": when.isoformat(),
        "weekday": calendar.day_name[when.weekday()],
        "day_of_year": day,
        "days_before": day - 1,
        "days_after": total - day,
        "days_in_year": total,
        "leap_year": total == 366,
        "iso_week": iso_week,
        "iso_week_year": iso_year,
        "quarter": (when.month - 1) // 3 + 1,
        "days_in_month": calendar.monthrange(when.year, when.month)[1],
        "percent_of_year": round(100 * day / total, 1),
    }


def between(a, b):
    """Days from a to b (negative if b is earlier), and the weekdays (Monday to Friday) in between, counting a, not b."""
    days = (b - a).days
    lo, hi = (a, b) if days >= 0 else (b, a)
    span = (hi - lo).days
    full, extra = divmod(span, 7)
    weekdays = full * 5 + sum(1 for i in range(extra) if (lo + timedelta(days=i)).weekday() < 5)
    return {"days": days, "weeks": abs(days) // 7, "and_days": abs(days) % 7, "weekdays": weekdays if days >= 0 else -weekdays}


def until(when, today, yearly=False):
    """Days until a date. yearly: if it has passed this year, count to the next one (birthdays, Christmas)."""
    if yearly:
        target = when.replace(year=today.year) if not (when.month == 2 and when.day == 29) else _feb29(today.year)
        if target < today:
            target = when.replace(year=today.year + 1) if not (when.month == 2 and when.day == 29) else _feb29(today.year + 1)
        when = target
    return {"date": when.isoformat(), "days": (when - today).days}


def _feb29(year):
    return date(year, 2, 29) if calendar.isleap(year) else date(year, 2, 28)


def year_progress(today):
    """How far through the year today is: day, total and percent (today counted as done)."""
    total = 366 if calendar.isleap(today.year) else 365
    day = today.timetuple().tm_yday
    return {"year": today.year, "day": day, "days_in_year": total, "percent": round(100 * day / total, 1), "days_left": total - day}

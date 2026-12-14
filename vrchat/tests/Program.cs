// Tests for EDX Days for VRChat's date rules, run as plain .NET in CI, against EDX Days' own
// spec/count-vectors.json (made by the Python package) and Python-made Easter and season answers.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using RBI.Days;

internal static class Program
{
    private static int _checks, _failures;
    private static string _root;

    private static int Main(string[] args)
    {
        _root = Path.GetFullPath(args.Length > 0 ? args[0] : ".");
        Run("Facts match spec/count-vectors.json", Facts);
        Run("Gaps and weekdays match", Between);
        Run("Countdowns match", Until);
        Run("Year progress matches", Progress);
        Run("Easter matches edx_days for 1583 to 3000", Easter);
        Run("Day numbers round-trip and agree with .NET's calendar", DayNumbers);
        Run("Seasons match Python", Seasons);
        Console.WriteLine();
        Console.WriteLine(_failures == 0 ? $"All {_checks} checks passed." : $"{_failures} of {_checks} checks FAILED.");
        return _failures == 0 ? 0 : 1;
    }

    private static void Run(string name, Action test)
    {
        int before = _checks, failedBefore = _failures;
        try { test(); }
        catch (Exception e) { Fail("crashed: " + e); }
        Console.WriteLine($"{(_failures == failedBefore ? "ok  " : "FAIL")} {name} ({_checks - before} checks)");
    }

    private static void Check(bool ok, string what) { _checks++; if (!ok) Fail(what); }
    private static void Equal<T>(T want, T got, string what) => Check(Equals(want, got), $"{what}: wanted {want}, got {got}");
    private static void Fail(string what) { _failures++; if (_failures <= 40) Console.WriteLine("  " + what); }

    private static JsonElement Vectors() => JsonDocument.Parse(File.ReadAllText(Path.Combine(_root, "spec/count-vectors.json"))).RootElement;

    private static int Key(string iso)
    {
        var p = iso.Split('-');
        return int.Parse(p[0], CultureInfo.InvariantCulture) * 10000 + int.Parse(p[1], CultureInfo.InvariantCulture) * 100 + int.Parse(p[2], CultureInfo.InvariantCulture);
    }

    private static void Facts()
    {
        string[] names = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        foreach (var f in Vectors().GetProperty("facts").EnumerateArray())
        {
            string iso = f.GetProperty("date").GetString();
            int k = Key(iso), y = k / 10000, m = (k / 100) % 100, d = k % 100;
            Equal(f.GetProperty("weekday").GetString(), EDXDays.WeekdayName(EDXDays.Weekday(y, m, d)), "weekday " + iso);
            Equal(f.GetProperty("day_of_year").GetInt32(), EDXDays.DayOfYear(y, m, d), "day of year " + iso);
            Equal(f.GetProperty("days_in_year").GetInt32(), EDXDays.DaysInYear(y), "days in year " + iso);
            Equal(f.GetProperty("leap_year").GetBoolean(), EDXDays.IsLeap(y), "leap " + iso);
            Equal(f.GetProperty("quarter").GetInt32(), EDXDays.Quarter(m), "quarter " + iso);
            Equal(f.GetProperty("days_in_month").GetInt32(), EDXDays.DaysInMonth(y, m), "days in month " + iso);
            Equal(f.GetProperty("iso_week").GetInt32(), EDXDays.IsoWeek(y, m, d), "ISO week " + iso);
            Equal(f.GetProperty("iso_week_year").GetInt32(), EDXDays.IsoWeekYear(y, m, d), "ISO week year " + iso);
            Check(Array.IndexOf(names, f.GetProperty("weekday").GetString()) >= 0, "weekday name " + iso);
        }
    }

    private static void Between()
    {
        foreach (var b in Vectors().GetProperty("between").EnumerateArray())
        {
            int a = Key(b.GetProperty("from").GetString()), c = Key(b.GetProperty("to").GetString());
            Equal(b.GetProperty("days").GetInt32(), EDXDays.DaysBetween(a, c), $"days {a} to {c}");
            Equal(b.GetProperty("weekdays").GetInt32(), EDXDays.WeekdaysBetween(a, c), $"weekdays {a} to {c}");
        }
    }

    private static void Until()
    {
        foreach (var u in Vectors().GetProperty("until").EnumerateArray())
        {
            int what = Key(u.GetProperty("what").GetString()), today = Key(u.GetProperty("today").GetString());
            int want = u.GetProperty("days").GetInt32();
            if (u.GetProperty("yearly").GetBoolean())
            {
                int next = EDXDays.NextOccurrence(today, (what / 100) % 100, what % 100);
                Equal(Key(u.GetProperty("date").GetString()), next, $"next {what} from {today}");
                Equal(want, EDXDays.DaysBetween(today, next), $"days until {what} yearly from {today}");
            }
            else
            {
                Equal(want, EDXDays.DaysBetween(today, what), $"days until {what} from {today}");
            }
        }
        Equal(11, EDXDays.DaysUntil(2026, 12, 14, 12, 25), "Christmas from 14 December 2026");
        Equal(0, EDXDays.DaysUntil(2026, 12, 25, 12, 25), "Christmas on Christmas Day");
        Equal(20270228, EDXDays.NextOccurrence(20260301, 2, 29), "29 February in a non-leap year falls on the 28th");
        Equal(20280229, EDXDays.NextOccurrence(20270301, 2, 29), "29 February in a leap year");
    }

    private static void Progress()
    {
        foreach (var p in Vectors().GetProperty("progress").EnumerateArray())
        {
            int y = p.GetProperty("year").GetInt32();
            int day = p.GetProperty("day").GetInt32();
            int k = EDXDays.KeyOfDayNumber(EDXDays.DayNumber(y, 1, 1) + day - 1);
            double want = p.GetProperty("percent").GetDouble();
            float got = EDXDays.YearPercent(y, (k / 100) % 100, k % 100);
            Check(Math.Abs(want - got) < 0.051, $"percent for day {day} of {y}: wanted {want}, got {got}");
            Equal(p.GetProperty("days_left").GetInt32(), EDXDays.DaysInYear(y) - day, "days left " + y + "/" + day);
        }
    }

    private static void Easter()
    {
        int n = 0;
        foreach (string line in File.ReadAllLines(Path.Combine(_root, "vrchat/tests/vectors/easter.tsv")))
        {
            if (line.StartsWith("#")) continue;
            var p = line.Split('\t');
            Equal(Key(p[1]), EDXDays.Easter(int.Parse(p[0], CultureInfo.InvariantCulture)), "Easter " + p[0]);
            n++;
        }
        Check(n > 1400, "Easter rows");
        Equal(20270328, EDXDays.NextEaster(20261214), "next Easter from 14 December 2026");
        Equal(20260405, EDXDays.NextEaster(20260405), "Easter Sunday counts as next Easter on the day");
    }

    private static void DayNumbers()
    {
        var day = new DateTime(1, 1, 1);
        for (int n = 0; n < 3652059; n += 37)
        {
            var d = day.AddDays(n);
            int k = d.Year * 10000 + d.Month * 100 + d.Day;
            Equal(n, EDXDays.DayNumber(d.Year, d.Month, d.Day), "DayNumber " + k);
            Equal(k, EDXDays.KeyOfDayNumber(n), "KeyOfDayNumber " + n);
            Equal(((int)d.DayOfWeek + 6) % 7, EDXDays.Weekday(d.Year, d.Month, d.Day), "weekday " + k);
            if (n % (37 * 50) == 0) Equal(ISOWeek.GetWeekOfYear(d), EDXDays.IsoWeek(d.Year, d.Month, d.Day), "ISO week vs .NET " + k);
        }
        Check(EDXDays.IsValid(2028, 2, 29) && !EDXDays.IsValid(2027, 2, 29) && !EDXDays.IsValid(2027, 13, 1), "IsValid");
        Equal("Monday 14 December 2026", EDXDays.LongDate(20261214), "LongDate");
        Equal("25 Dec", EDXDays.ShortDate(20261225), "ShortDate");
    }

    private static void Seasons()
    {
        var s = new (bool easter, int fm, int fd, int tm, int td, int before, int after)[]
        {
            (false, 12, 1, 1, 6, 0, 0), (false, 10, 25, 11, 1, 0, 0), (false, 3, 1, 3, 1, 0, 0), (false, 2, 29, 3, 1, 0, 0),
            (true, 0, 0, 0, 0, 2, 1), (true, 0, 0, 0, 0, 0, 0), (true, 0, 0, 0, 0, 46, 0), (false, 1, 1, 12, 31, 0, 0),
        };
        foreach (string line in File.ReadAllLines(Path.Combine(_root, "vrchat/tests/vectors/seasons.tsv")))
        {
            if (line.StartsWith("#")) continue;
            var p = line.Split('\t');
            int k = Key(p[0]);
            for (int i = 0; i < s.Length; i++)
            {
                var x = s[i];
                Equal(p[1][i] == '1', SeasonRules.InSeason(k, x.easter, x.fm, x.fd, x.tm, x.td, x.before, x.after), $"season {i} on {p[0]}");
            }
        }
    }
}

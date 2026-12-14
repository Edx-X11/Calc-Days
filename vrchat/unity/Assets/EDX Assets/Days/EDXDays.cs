// EDX Days for VRChat, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// Date sums for UdonSharp with no DateTime maths: everything is whole numbers, so it behaves the same on every
// player's machine and in tests. The same rules as EDX Days (days.etworks.xyz) and its Python package,
// tested against the same spec/count-vectors.json file.
//
//   int left = EDXDays.DaysUntil(2026, 12, 14, 12, 25);        // 11: the next 25 December, counting from 14 December
//   int e = EDXDays.Easter(2027);                              // 20270328 (a yyyymmdd key)
//   float pct = EDXDays.YearPercent(2026, 12, 14);             // 95.3
//
// A "key" is a date as yyyymmdd in one int (20261214), handy to store, compare or sync.

namespace RBI.Days
{
    public static class EDXDays
    {
        public static bool IsLeap(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
        }

        public static int DaysInYear(int year)
        {
            return IsLeap(year) ? 366 : 365;
        }

        public static int DaysInMonth(int year, int month)
        {
            if (month == 2) return IsLeap(year) ? 29 : 28;
            if (month == 4 || month == 6 || month == 9 || month == 11) return 30;
            return 31;
        }

        public static bool IsValid(int year, int month, int day)
        {
            return year >= 1 && year <= 9999 && month >= 1 && month <= 12 && day >= 1 && day <= DaysInMonth(year, month);
        }

        /// 1 for 1 January.
        public static int DayOfYear(int year, int month, int day)
        {
            int n = day;
            for (int m = 1; m < month; m++) n += DaysInMonth(year, m);
            return n;
        }

        /// Days since 1 January of year 1 (that day is 0). Differences of these are gaps in days.
        public static int DayNumber(int year, int month, int day)
        {
            int y = year - 1;
            return y * 365 + y / 4 - y / 100 + y / 400 + DayOfYear(year, month, day) - 1;
        }

        public static int DayNumberOfKey(int key)
        {
            return DayNumber(key / 10000, (key / 100) % 100, key % 100);
        }

        /// The date key for a day number (the reverse of DayNumber).
        public static int KeyOfDayNumber(int n)
        {
            int year = n / 366 + 1;   // a little early, then walk forward
            while (DayNumber(year + 1, 1, 1) <= n) year++;
            int rest = n - DayNumber(year, 1, 1);
            int month = 1;
            while (rest >= DaysInMonth(year, month)) { rest -= DaysInMonth(year, month); month++; }
            return Key(year, month, rest + 1);
        }

        public static int Key(int year, int month, int day)
        {
            return year * 10000 + month * 100 + day;
        }

        /// 0 = Monday ... 6 = Sunday (1 January of year 1 was a Monday).
        public static int Weekday(int year, int month, int day)
        {
            return DayNumber(year, month, day) % 7;
        }

        public static string WeekdayName(int weekday)
        {
            string[] names = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            return names[((weekday % 7) + 7) % 7];
        }

        public static string MonthName(int month)
        {
            string[] names = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            return month >= 1 && month <= 12 ? names[month - 1] : "";
        }

        /// "Monday 14 December 2026"
        public static string LongDate(int key)
        {
            int y = key / 10000, m = (key / 100) % 100, d = key % 100;
            return WeekdayName(Weekday(y, m, d)) + " " + d + " " + MonthName(m) + " " + y;
        }

        /// "14 Dec"
        public static string ShortDate(int key)
        {
            string m = MonthName((key / 100) % 100);
            return (key % 100) + " " + (m.Length > 3 ? m.Substring(0, 3) : m);
        }

        public static int Quarter(int month)
        {
            return (month - 1) / 3 + 1;
        }

        /// ISO 8601 week number (weeks start on Monday; week 1 holds the year's first Thursday).
        public static int IsoWeek(int year, int month, int day)
        {
            int thursday = DayNumber(year, month, day) - Weekday(year, month, day) + 3;
            int isoYear = KeyOfDayNumber(thursday) / 10000;
            return (thursday - DayNumber(isoYear, 1, 1)) / 7 + 1;
        }

        public static int IsoWeekYear(int year, int month, int day)
        {
            return KeyOfDayNumber(DayNumber(year, month, day) - Weekday(year, month, day) + 3) / 10000;
        }

        /// Easter Sunday (Western churches, Gregorian computus) as a date key.
        public static int Easter(int year)
        {
            int a = year % 19, b = year / 100, c = year % 100;
            int d = b / 4, e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4, k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31;
            int day = (h + l - 7 * m + 114) % 31 + 1;
            return Key(year, month, day);
        }

        /// Days from one date to another (negative if "to" is earlier).
        public static int DaysBetween(int fromKey, int toKey)
        {
            return DayNumberOfKey(toKey) - DayNumberOfKey(fromKey);
        }

        /// Monday-to-Friday days from one date to another, counting "from" and not "to" (negative if "to" is earlier).
        public static int WeekdaysBetween(int fromKey, int toKey)
        {
            int a = DayNumberOfKey(fromKey), b = DayNumberOfKey(toKey);
            int sign = 1;
            if (b < a) { int t = a; a = b; b = t; sign = -1; }
            int span = b - a;
            int count = (span / 7) * 5;
            for (int i = 0; i < span % 7; i++) if ((a + i) % 7 < 5) count++;
            return count * sign;
        }

        /// The next time month/day comes round, on or after today (29 February falls on the 28th in other years).
        public static int NextOccurrence(int todayKey, int month, int day)
        {
            int year = todayKey / 10000;
            int key = Yearly(year, month, day);
            if (key < todayKey) key = Yearly(year + 1, month, day);
            return key;
        }

        private static int Yearly(int year, int month, int day)
        {
            if (month == 2 && day == 29 && !IsLeap(year)) day = 28;
            return Key(year, month, day);
        }

        /// The next Easter on or after today.
        public static int NextEaster(int todayKey)
        {
            int key = Easter(todayKey / 10000);
            return key < todayKey ? Easter(todayKey / 10000 + 1) : key;
        }

        /// Days until the next month/day, from a date (0 when it's today).
        public static int DaysUntil(int year, int month, int day, int toMonth, int toDay)
        {
            int today = Key(year, month, day);
            return DaysBetween(today, NextOccurrence(today, toMonth, toDay));
        }

        /// How much of the year is done, today counted as done, to one decimal place (95.3).
        public static float YearPercent(int year, int month, int day)
        {
            int tenths = (DayOfYear(year, month, day) * 2000 / DaysInYear(year) + 1) / 2;   // rounds halves up
            return tenths / 10f;
        }

        /// The same, from 0 to 1, for rings and bars.
        public static float YearFraction(int year, int month, int day)
        {
            return DayOfYear(year, month, day) / (float)DaysInYear(year);
        }
    }
}

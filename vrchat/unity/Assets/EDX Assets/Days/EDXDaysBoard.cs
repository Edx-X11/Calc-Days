// EDX Days for VRChat, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// A board with a ring showing how much of the year is done and countdowns to the days you choose, each by the
// player's own clock (so midnight is their midnight). Make one with EDX Assets > Days > Create Days Board.
//
// Countdowns are set in the Inspector, one row per event: a name, a month and a day, and a year (0 = every year).
// Month 0 means Easter, worked out for each year. Past one-off events disappear by themselves.
//
// For your own scripts:
//   board.todayKey                    today as yyyymmdd
//   board._DaysUntil(index)           days until countdown number index (-1 if it's over)
//   Listeners get _OnNewDay when the date changes (and at start), and _OnCountdownToday when one of the
//   countdowns is today. board.todayEventName says which.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.Udon;
using RBI.Core;

namespace RBI.Days
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class EDXDaysBoard : UdonSharpBehaviour
    {
        [Header("Countdowns (month 0 = Easter, year 0 = every year)")]
        public string[] eventNames = { "Christmas", "Hogmanay", "Burns Night", "Easter", "Halloween", "Bonfire Night" };
        public int[] eventMonths = { 12, 12, 1, 0, 10, 11 };
        public int[] eventDays = { 25, 31, 25, 0, 31, 5 };
        public int[] eventYears = { 0, 0, 0, 0, 0, 0 };

        [Header("Board")]
        public Image yearRing;
        public Text percentText;
        public Text yearText;
        public Text dateText;
        public Text dayText;
        public Text leftText;
        public Text[] rowNames;
        public Text[] rowDates;
        public Text[] rowCounts;
        public GameObject[] rows;

        [Header("Events")]
        public UdonBehaviour[] listeners;
        public string newDayEvent = "_OnNewDay";
        public string countdownTodayEvent = "_OnCountdownToday";

        [System.NonSerialized] public int todayKey;
        [System.NonSerialized] public string todayEventName = "";

        private void Start()
        {
            _Refresh();
            SendCustomEventDelayedSeconds(nameof(_Tick), 20f);
        }

        public void _Tick()
        {
            System.DateTime now = System.DateTime.Now;
            if (EDXDays.Key(now.Year, now.Month, now.Day) != todayKey) _Refresh();
            SendCustomEventDelayedSeconds(nameof(_Tick), 20f);
        }

        /// Redraws everything for the player's current date.
        public void _Refresh()
        {
            System.DateTime now = System.DateTime.Now;
            int y = now.Year, m = now.Month, d = now.Day;
            todayKey = EDXDays.Key(y, m, d);
            int dayOfYear = EDXDays.DayOfYear(y, m, d), total = EDXDays.DaysInYear(y);

            if (yearRing != null) yearRing.fillAmount = EDXDays.YearFraction(y, m, d);
            if (percentText != null)
            {
                int tenths = Mathf.RoundToInt(EDXDays.YearPercent(y, m, d) * 10f);   // "95.3%" whatever the player's language
                percentText.text = (tenths / 10) + "." + (tenths % 10) + "%";
            }
            if (yearText != null) yearText.text = "of " + y + " is done";
            if (dateText != null) dateText.text = EDXDays.LongDate(todayKey);
            if (dayText != null) dayText.text = "Day " + dayOfYear + " of " + total + ", week " + EDXDays.IsoWeek(y, m, d);
            if (leftText != null)
            {
                int left = total - dayOfYear;
                leftText.text = left == 0 ? "The last day of " + y + "." : left + (left == 1 ? " day" : " days") + " left in " + y + ".";
            }

            DrawRows();
            EDXEvents.Send(listeners, newDayEvent);
            if (todayEventName.Length > 0) EDXEvents.Send(listeners, countdownTodayEvent);
        }

        /// Days until countdown number index, or -1 if it's a one-off that has passed (or index is out of range).
        public int _DaysUntil(int index)
        {
            int when = NextDate(index);
            return when < 0 ? -1 : EDXDays.DaysBetween(todayKey, when);
        }

        /// The date key the countdown next falls on, or -1.
        public int _NextDate(int index)
        {
            return NextDate(index);
        }

        private int NextDate(int index)
        {
            if (eventMonths == null || index < 0 || index >= eventMonths.Length) return -1;
            int month = eventMonths[index];
            int day = eventDays != null && index < eventDays.Length ? eventDays[index] : 1;
            int year = eventYears != null && index < eventYears.Length ? eventYears[index] : 0;
            if (month == 0)
            {
                if (year == 0) return EDXDays.NextEaster(todayKey);
                int easter = EDXDays.Easter(year);
                return easter >= todayKey ? easter : -1;
            }
            if (month < 1 || month > 12 || day < 1 || day > 31) return -1;
            if (year == 0) return EDXDays.NextOccurrence(todayKey, month, Mathf.Min(day, month == 2 ? 29 : EDXDays.DaysInMonth(2001, month)));
            if (!EDXDays.IsValid(year, month, day)) return -1;
            int key = EDXDays.Key(year, month, day);
            return key >= todayKey ? key : -1;
        }

        private void DrawRows()
        {
            int count = eventNames == null ? 0 : eventNames.Length;
            int[] order = new int[count];
            int[] dates = new int[count];
            int shown = 0;
            todayEventName = "";
            for (int i = 0; i < count; i++)
            {
                int when = NextDate(i);
                if (when < 0) continue;
                // insertion sort by date: lists are short
                int j = shown;
                while (j > 0 && dates[j - 1] > when) { dates[j] = dates[j - 1]; order[j] = order[j - 1]; j--; }
                dates[j] = when;
                order[j] = i;
                shown++;
                if (when == todayKey) todayEventName = todayEventName.Length == 0 ? eventNames[i] : todayEventName + ", " + eventNames[i];
            }
            int slots = rows == null ? 0 : rows.Length;
            for (int r = 0; r < slots; r++)
            {
                bool used = r < shown;
                if (rows[r] != null) rows[r].SetActive(used);
                if (!used) continue;
                int days = EDXDays.DaysBetween(todayKey, dates[r]);
                if (rowNames != null && r < rowNames.Length && rowNames[r] != null) rowNames[r].text = eventNames[order[r]];
                if (rowDates != null && r < rowDates.Length && rowDates[r] != null) rowDates[r].text = EDXDays.WeekdayName(EDXDays.Weekday(dates[r] / 10000, (dates[r] / 100) % 100, dates[r] % 100)).Substring(0, 3) + " " + EDXDays.ShortDate(dates[r]);
                if (rowCounts != null && r < rowCounts.Length && rowCounts[r] != null)
                {
                    rowCounts[r].text = days == 0 ? "Today!" : (days == 1 ? "Tomorrow" : days + " days");
                    rowCounts[r].color = days == 0 ? new Color(0.561f, 0.839f, 0.647f) : new Color(0.945f, 0.875f, 0.890f);
                }
            }
        }
    }
}

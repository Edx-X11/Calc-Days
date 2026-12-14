// EDX Days for VRChat, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The season test behind EDXSeasonal, kept apart so it can be tested without Unity.

namespace RBI.Days
{
    public static class SeasonRules
    {
        /// Whether the date key is in a season from fromMonth/fromDay to toMonth/toDay (both included, may wrap over
        /// New Year), or, with aroundEaster, from daysBefore before Easter Sunday to daysAfter after it.
        public static bool InSeason(int key, bool aroundEaster, int fromMonth, int fromDay, int toMonth, int toDay, int daysBefore, int daysAfter)
        {
            int year = key / 10000;
            if (aroundEaster)
            {
                int today = EDXDays.DayNumberOfKey(key);
                // this year's Easter, or next year's when the season reaches back over New Year
                for (int y = year; y <= year + 1; y++)
                {
                    int easter = EDXDays.DayNumberOfKey(EDXDays.Easter(y));
                    if (today >= easter - daysBefore && today <= easter + daysAfter) return true;
                }
                return false;
            }
            int md = (key / 100) % 100 * 100 + key % 100;
            int from = fromMonth * 100 + fromDay;
            int to = toMonth * 100 + toDay;
            return from <= to ? md >= from && md <= to : md >= from || md <= to;
        }
    }
}

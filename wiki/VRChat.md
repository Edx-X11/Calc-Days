# EDX Days in VRChat

A VCC package for VRChat worlds, built on [E_DX Udon Core](https://github.com/Edx-X11/seedgen/wiki/Udon-Core). In the VRChat Creator Companion: **Settings → Packages → Add Repository** with `https://days.etworks.xyz/vpm.json`, then add **EDX Days for VRChat** (VCC adds Udon Core with it). Or download [EDX-Days.unitypackage](https://days.etworks.xyz/vrchat/EDX-Days.unitypackage) and import E_DX Udon Core too. Needs VRChat Worlds SDK 3.10.4 or newer.

Everything uses each player's own clock and calendar, so midnight is their midnight. Nothing is synced.

## Days Board

**EDX Assets → Days → Create Days Board.** A ring shows how much of the year is done, with today's date, the day and ISO week, and the days left. Below it are up to six countdowns, soonest first. On the day itself it shows **Today!**.

Set the countdowns on the board's **EDX Days Board** component, one row per event across the four lists:

| List | What goes in it |
| --- | --- |
| Event Names | what to call it |
| Event Months | 1 to 12, or **0 for Easter** (worked out for each year) |
| Event Days | the day of the month |
| Event Years | **0 for every year**, or a year for a one-off (it disappears once it's passed) |

The defaults are Christmas, Hogmanay, Burns Night, Easter, Halloween and Bonfire Night. 29 February counts down to 28 February in years without one.

Listeners get `_OnNewDay` (at start and when the date changes) and `_OnCountdownToday` (when a countdown is today; `board.todayEventName` says which). From scripts: `board.todayKey`, `board._DaysUntil(index)` and `board._NextDate(index)`.

## EDX Seasonal

Turns things on for part of the year. Select an object and use **EDX Assets → Days → Add Seasonal Switch** (or Add Component). Then:

- **In Season Objects**: shown in the season. **Outside Season Objects**: shown the rest of the year.
- **From / To** month and day, both included. A season can wrap over New Year, like 1 December to 6 January.
- Or tick **Around Easter** and give the days before and after Easter Sunday (2 before and 1 after covers Good Friday to Easter Monday).

`seasonal.inSeason`, plus the `_OnSeasonStart` and `_OnSeasonEnd` events.

## EDXDays for your scripts

Whole-number date maths, with dates as `yyyymmdd` keys. Everything is in the `RBI.Days` namespace (`using RBI.Days;`):

```csharp
int left = EDXDays.DaysUntil(2026, 12, 14, 12, 25);   // 11
int easter = EDXDays.Easter(2027);                    // 20270328
int gap = EDXDays.DaysBetween(20261214, 20270101);    // 18
int work = EDXDays.WeekdaysBetween(20261214, 20261221); // 5
float pct = EDXDays.YearPercent(2026, 12, 14);         // 95.3
string s = EDXDays.LongDate(20261214);                 // "Monday 14 December 2026"
```

## Tested

On every push, EDXDays is compiled with .NET and checked against this repository's `spec/count-vectors.json` (made by the Python package), Easter for every year from 1583 to 3000, .NET's own calendar for about 100,000 dates, and Python's answers for the season rules.

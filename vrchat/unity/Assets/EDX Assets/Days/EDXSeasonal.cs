// EDX Days for VRChat, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// Turns things on for part of the year and off for the rest, by each player's own date: Christmas decorations
// in December, pumpkins for Halloween, fireworks for Bonfire Night, eggs around Easter. No networking: every
// player's world follows their own calendar.
//
// Add it to any GameObject (Add Component > EDX Seasonal, or EDX Assets > Days > Add Seasonal Switch), list the
// objects to switch, and set the season:
//   From / To month and day, both included. A season can wrap over New Year (1 December to 6 January).
//   Or tick "Around Easter" and give days before and after Easter Sunday instead.
// "Outside the season" lists objects that should show the rest of the year instead (summer furniture, say).
//
// For your own scripts: seasonal.inSeason, and listeners get _OnSeasonStart and _OnSeasonEnd.
using UdonSharp;
using UnityEngine;
using VRC.Udon;
using RBI.Core;

namespace RBI.Days
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class EDXSeasonal : UdonSharpBehaviour
    {
        [Header("What to switch")]
        public GameObject[] inSeasonObjects;
        public GameObject[] outsideSeasonObjects;

        [Header("When (both days included)")]
        [Range(1, 12)] public int fromMonth = 12;
        [Range(1, 31)] public int fromDay = 1;
        [Range(1, 12)] public int toMonth = 1;
        [Range(1, 31)] public int toDay = 6;

        [Header("Or around Easter")]
        public bool aroundEaster;
        [Tooltip("Days before Easter Sunday the season starts (2 = Good Friday).")]
        public int daysBeforeEaster = 2;
        [Tooltip("Days after Easter Sunday the season ends (1 = Easter Monday).")]
        public int daysAfterEaster = 1;

        [Header("Events")]
        public UdonBehaviour[] listeners;
        public string seasonStartEvent = "_OnSeasonStart";
        public string seasonEndEvent = "_OnSeasonEnd";

        [System.NonSerialized] public bool inSeason;
        private bool _known;
        private int _checkedKey;

        private void Start()
        {
            _Check();
            SendCustomEventDelayedSeconds(nameof(_Tick), 30f);
        }

        public void _Tick()
        {
            System.DateTime now = System.DateTime.Now;
            if (EDXDays.Key(now.Year, now.Month, now.Day) != _checkedKey) _Check();
            SendCustomEventDelayedSeconds(nameof(_Tick), 30f);
        }

        /// Checks the date now and switches if the season has started or ended.
        public void _Check()
        {
            System.DateTime now = System.DateTime.Now;
            _checkedKey = EDXDays.Key(now.Year, now.Month, now.Day);
            bool on = _IsInSeason(_checkedKey);
            if (_known && on == inSeason) return;
            bool changed = _known;
            _known = true;
            inSeason = on;
            SetAll(inSeasonObjects, on);
            SetAll(outsideSeasonObjects, !on);
            if (changed || on) EDXEvents.Send(listeners, on ? seasonStartEvent : seasonEndEvent);
        }

        /// Whether a date (yyyymmdd) is in this season.
        public bool _IsInSeason(int key)
        {
            return SeasonRules.InSeason(key, aroundEaster, fromMonth, fromDay, toMonth, toDay, daysBeforeEaster, daysAfterEaster);
        }

        private void SetAll(GameObject[] objects, bool active)
        {
            if (objects == null) return;
            for (int i = 0; i < objects.Length; i++) if (objects[i] != null) objects[i].SetActive(active);
        }
    }
}

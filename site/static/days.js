// EDX Days for the browser (and Node, for tests): the same date reading and counting as the Python package
// (edx_days/), checked against the same spec/parse-vectors.tsv. Dates are plain UTC days: no time zones.
(function (root) {
  'use strict';

  var MONTH_NAMES = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
  var DAY_NAMES = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
  var MONTHS = {}, WEEKDAYS = {};
  MONTH_NAMES.forEach(function (m, i) { MONTHS[m.toLowerCase()] = i + 1; MONTHS[m.slice(0, 3).toLowerCase()] = i + 1; });
  MONTHS.sept = 9;
  DAY_NAMES.forEach(function (d, i) { WEEKDAYS[d.toLowerCase()] = i; WEEKDAYS[d.slice(0, 3).toLowerCase()] = i; });
  WEEKDAYS.tues = 1; WEEKDAYS.weds = 2; WEEKDAYS.thur = 3; WEEKDAYS.thurs = 3;

  var UNITS = ['zero', 'one', 'two', 'three', 'four', 'five', 'six', 'seven', 'eight', 'nine', 'ten', 'eleven', 'twelve', 'thirteen', 'fourteen', 'fifteen', 'sixteen', 'seventeen', 'eighteen', 'nineteen'];
  var TENS = { twenty: 20, thirty: 30, forty: 40, fifty: 50, sixty: 60, seventy: 70, eighty: 80, ninety: 90 };
  var ORDINALS = { first: 1, second: 2, third: 3, fourth: 4, fifth: 5, sixth: 6, seventh: 7, eighth: 8, ninth: 9, tenth: 10, eleventh: 11, twelfth: 12, thirteenth: 13, fourteenth: 14, fifteenth: 15, sixteenth: 16, seventeenth: 17, eighteenth: 18, nineteenth: 19, twentieth: 20, thirtieth: 30 };
  var WORDS = {};
  UNITS.forEach(function (w, i) { WORDS[w] = i; });
  Object.keys(TENS).forEach(function (k) { WORDS[k] = TENS[k]; });
  Object.keys(ORDINALS).forEach(function (k) { WORDS[k] = ORDINALS[k]; });
  WORDS.oh = 0; WORDS.a = 1; WORDS.an = 1;

  var NAMED_DAYS = {
    'new year': [1, 1], 'new years day': [1, 1], "new year's day": [1, 1],
    'burns night': [1, 25], 'valentines day': [2, 14], "valentine's day": [2, 14], 'valentines': [2, 14],
    'st patricks day': [3, 17], "st patrick's day": [3, 17], 'halloween': [10, 31],
    'bonfire night': [11, 5], 'guy fawkes night': [11, 5], 'st andrews day': [11, 30], "st andrew's day": [11, 30],
    'christmas eve': [12, 24], 'christmas': [12, 25], 'christmas day': [12, 25], 'xmas': [12, 25],
    'boxing day': [12, 26], 'hogmanay': [12, 31], 'new years eve': [12, 31], "new year's eve": [12, 31]
  };
  var UNIT_DAYS = { day: 1, days: 1, week: 7, weeks: 7, fortnight: 14, fortnights: 14 };

  // ---------------------------------------------------------------- plain dates: { y, m, d }
  function make(y, m, d) {
    if (!(m >= 1 && m <= 12 && d >= 1 && y >= 1 && y <= 9999)) return null;
    var t = new Date(Date.UTC(2000, m - 1, d)); t.setUTCFullYear(y);
    return t.getUTCMonth() === m - 1 && t.getUTCDate() === d ? { y: y, m: m, d: d } : null;
  }
  function ms(x) { var t = new Date(Date.UTC(2000, x.m - 1, x.d)); t.setUTCFullYear(x.y); return t.getTime(); }
  function fromMs(n) { var t = new Date(n); return { y: t.getUTCFullYear(), m: t.getUTCMonth() + 1, d: t.getUTCDate() }; }
  function addDays(x, n) { return fromMs(ms(x) + n * 86400000); }
  function diff(a, b) { return Math.round((ms(b) - ms(a)) / 86400000); }
  function weekday(x) { return (new Date(ms(x)).getUTCDay() + 6) % 7; }          // Monday 0, as in Python
  function iso(x) { return String(x.y).padStart(4, '0') + '-' + String(x.m).padStart(2, '0') + '-' + String(x.d).padStart(2, '0'); }
  function parseIso(s) { var m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(s); return m ? make(+m[1], +m[2], +m[3]) : null; }
  function isLeap(y) { return (y % 4 === 0 && y % 100 !== 0) || y % 400 === 0; }
  function same(a, b) { return !!a && !!b && a.y === b.y && a.m === b.m && a.d === b.d; }
  function today(now) { now = now || new Date(); return { y: now.getFullYear(), m: now.getMonth() + 1, d: now.getDate() }; }

  function easter(year) {
    var a = year % 19, b = Math.floor(year / 100), c = year % 100, d = Math.floor(b / 4), e = b % 4;
    var f = Math.floor((b + 8) / 25), g = Math.floor((b - f + 1) / 3), h = (19 * a + b - d - g + 15) % 30;
    var i = Math.floor(c / 4), k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7, mm = Math.floor((a + 11 * h + 22 * l) / 451);
    var n = h + l - 7 * mm + 114;
    return { y: year, m: Math.floor(n / 31), d: (n % 31) + 1 };
  }

  // ---------------------------------------------------------------- reading numbers in words
  function smallNumber(t) {
    if (!t.length) return [null, 0];
    var m = /^(\d+)(st|nd|rd|th)?$/.exec(t[0]);
    if (m) return [parseInt(m[1], 10), 1];
    if (t[0] in TENS && t.length > 1 && t[1] in WORDS && WORDS[t[1]] > 0 && WORDS[t[1]] < 10 && ['oh', 'a', 'an'].indexOf(t[1]) < 0) return [TENS[t[0]] + WORDS[t[1]], 2];
    if (t[0] in WORDS && t[0] !== 'a' && t[0] !== 'an') return [WORDS[t[0]], 1];
    return [null, 0];
  }
  function yearFrom(t) {
    t = t.filter(function (x) { return x !== 'and'; });
    if (t.length === 1 && /^\d+$/.test(t[0])) return parseInt(t[0], 10);
    var at = t.indexOf('thousand');
    if (at >= 0) {
      var th = smallNumber(t.slice(0, at)), rest = t.slice(at + 1);
      if (th[0] === null || th[1] !== at) return null;
      if (!rest.length) return th[0] * 1000;
      var tail = smallNumber(rest);
      return tail[0] !== null && tail[1] === rest.length ? th[0] * 1000 + tail[0] : null;
    }
    var chunks = [], i = 0;
    while (i < t.length) {
      var v = smallNumber(t.slice(i));
      if (v[0] === null) return null;
      chunks.push(v[0]); i += v[1];
    }
    if (chunks.length === 2) return chunks[0] * 100 + chunks[1];
    if (chunks.length === 3 && chunks[1] === 0 && t.filter(function (x) { return x === 'oh'; }).length === 1) return chunks[0] * 100 + chunks[2];
    return null;
  }

  function relative(t, now) {
    var w = t.join(' ');
    if (w === 'today' || w === 'now') return now;
    if (w === 'tomorrow') return addDays(now, 1);
    if (w === 'yesterday') return addDays(now, -1);
    if (w === 'day after tomorrow' || w === 'the day after tomorrow') return addDays(now, 2);
    if (w === 'day before yesterday' || w === 'the day before yesterday') return addDays(now, -2);
    var sign = 0, body = t;
    if (t[0] === 'in') { sign = 1; body = t.slice(1); }
    else if (t[t.length - 1] === 'ago') { sign = -1; body = t.slice(0, -1); }
    else if (t.length >= 2 && t[t.length - 2] === 'from' && t[t.length - 1] === 'now') { sign = 1; body = t.slice(0, -2); }
    if (sign && body.length && body[body.length - 1] in UNIT_DAYS) {
      var n;
      if (body.length === 1) n = [1, 0];
      else if (body.length === 2 && (body[0] === 'a' || body[0] === 'an')) n = [1, 1];
      else n = smallNumber(body.slice(0, -1));
      if (n[0] !== null && n[1] === body.length - 1) return addDays(now, sign * n[0] * UNIT_DAYS[body[body.length - 1]]);
    }
    if (t.length === 2 && ['next', 'last', 'this'].indexOf(t[0]) >= 0 && t[1] in WEEKDAYS) {
      var want = WEEKDAYS[t[1]], wd = weekday(now), ahead = ((want - wd) % 7 + 7) % 7;
      if (t[0] === 'next') return addDays(now, ahead || 7);
      if (t[0] === 'last') return addDays(now, -((((wd - want) % 7) + 7) % 7 || 7));
      return addDays(now, ahead);
    }
    if (t.length === 1 && t[0] in WEEKDAYS) return addDays(now, ((WEEKDAYS[t[0]] - weekday(now)) % 7 + 7) % 7);
    return null;
  }

  /** A date from text, or null. now ({y,m,d}) is used for "tomorrow", "next friday" and dates with no year. */
  function parseDate(text, now) {
    now = now || today();
    var clean = String(text || '').toLowerCase().replace(/’/g, "'").trim();
    if (!clean) return null;
    var isoM = /^(\d{4})-(\d{1,2})-(\d{1,2})$/.exec(clean);
    if (isoM) return make(+isoM[1], +isoM[2], +isoM[3]);
    var tokens = clean.replace(/[\/,.\-]/g, ' ').split(/\s+/).filter(Boolean);
    var rel = relative(tokens, now);
    if (rel) return rel;

    var phrase = tokens.filter(function (x) { return x !== 'the'; }).join(' ');
    var names = Object.keys(NAMED_DAYS).sort(function (a, b) { return b.length - a.length; });
    for (var i = 0; i < names.length; i++) {
      var cands = [names[i], names[i].replace(/'/g, '')];
      for (var j = 0; j < 2; j++) {
        var c = cands[j];
        if (phrase === c || phrase.indexOf(c + ' ') === 0) {
          var rest = phrase.slice(c.length).split(' ').filter(Boolean);
          var y = rest.length ? yearFrom(rest) : now.y;
          return y ? make(y, NAMED_DAYS[names[i]][0], NAMED_DAYS[names[i]][1]) : null;
        }
      }
    }
    if (phrase === 'easter' || phrase.indexOf('easter ') === 0) {
      var r = phrase.split(' ').slice(1).filter(function (x) { return x !== 'sunday'; });
      var ey = r.length ? yearFrom(r) : now.y;
      return ey ? easter(ey) : null;
    }

    tokens = tokens.filter(function (x) { return x !== 'the' && x !== 'of' && x !== 'on'; });
    if (tokens.length && tokens[0] in WEEKDAYS) tokens = tokens.slice(1);
    var mp = -1;
    for (var k = 0; k < tokens.length; k++) if (tokens[k] in MONTHS) { mp = k; break; }
    if (mp < 0) {
      if ((tokens.length === 2 || tokens.length === 3) && tokens.every(function (x) { return /^\d+$/.test(x); })) {
        var yy = tokens.length === 3 ? parseInt(tokens[2], 10) : now.y;
        if (tokens.length === 3 && tokens[2].length === 2) yy += 2000;
        return make(yy, parseInt(tokens[1], 10), parseInt(tokens[0], 10));
      }
      return null;
    }
    var month = MONTHS[tokens[mp]], before = tokens.slice(0, mp), after = tokens.slice(mp + 1), day, year;
    if (before.length) {
      var b = smallNumber(before);
      if (b[1] !== before.length) return null;
      day = b[0]; year = after.length ? yearFrom(after) : now.y;
    } else {
      var a = smallNumber(after);
      if (a[0] === null) return null;
      day = a[0]; year = after.slice(a[1]).length ? yearFrom(after.slice(a[1])) : now.y;
    }
    if (day === null || year === null) return null;
    return make(year, month, day);
  }

  // ---------------------------------------------------------------- counting
  function dayOfYear(x) { return diff({ y: x.y, m: 1, d: 1 }, x) + 1; }
  function isoWeek(x) {
    var wd = weekday(x), thursday = addDays(x, 3 - wd);
    return [thursday.y, Math.floor((dayOfYear(thursday) - 1) / 7) + 1];
  }
  function round1(n) { return Math.round(n * 10) / 10; }
  function facts(x) {
    var total = isLeap(x.y) ? 366 : 365, day = dayOfYear(x), w = isoWeek(x);
    return {
      date: iso(x), weekday: DAY_NAMES[weekday(x)], day_of_year: day, days_before: day - 1, days_after: total - day,
      days_in_year: total, leap_year: total === 366, iso_week: w[1], iso_week_year: w[0],
      quarter: Math.floor((x.m - 1) / 3) + 1, days_in_month: new Date(Date.UTC(2000, x.m, 0)).getUTCDate() - (x.m === 2 && !isLeap(x.y) ? 1 : 0),
      percent_of_year: round1(100 * day / total)
    };
  }
  function between(a, b) {
    var days = diff(a, b), lo = days >= 0 ? a : b, span = Math.abs(days), full = Math.floor(span / 7), extra = span % 7, wd = full * 5;
    for (var i = 0; i < extra; i++) if (weekday(addDays(lo, i)) < 5) wd++;
    return { days: days, weeks: Math.floor(span / 7), and_days: span % 7, weekdays: days >= 0 ? wd : -wd };
  }
  function feb29(y) { return isLeap(y) ? make(y, 2, 29) : make(y, 2, 28); }
  function until(x, now, yearly) {
    if (yearly) {
      var t = x.m === 2 && x.d === 29 ? feb29(now.y) : make(now.y, x.m, x.d);
      if (diff(now, t) < 0) t = x.m === 2 && x.d === 29 ? feb29(now.y + 1) : make(now.y + 1, x.m, x.d);
      x = t;
    }
    return { date: iso(x), days: diff(now, x) };
  }
  function yearProgress(now) {
    var total = isLeap(now.y) ? 366 : 365, day = dayOfYear(now);
    return { year: now.y, day: day, days_in_year: total, percent: round1(100 * day / total), days_left: total - day };
  }
  /** True if the text names its own year (it reads the same four years from now). */
  function hasYear(text, now) {
    var later = { y: now.y + 4, m: now.m, d: Math.min(now.d, 28) };
    var a = parseDate(text, now);
    return !!a && same(a, parseDate(text, later));
  }
  function format(x, opts) {
    return new Date(ms(x)).toLocaleDateString('en-GB', Object.assign({ weekday: 'long', day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' }, opts || {}));
  }

  var api = {
    parseDate: parseDate, facts: facts, between: between, until: until, yearProgress: yearProgress, easter: easter,
    hasYear: hasYear, today: today, iso: iso, parseIso: parseIso, make: make, addDays: addDays, diff: diff,
    weekday: weekday, isLeap: isLeap, format: format, NAMED_DAYS: NAMED_DAYS, MONTH_NAMES: MONTH_NAMES, DAY_NAMES: DAY_NAMES
  };
  if (typeof module === 'object' && module.exports) module.exports = api; else root.Days = api;
})(this);

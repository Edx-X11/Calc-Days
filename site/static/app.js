// EDX Days website: the year ring, the date reader, days between, and countdowns. Date logic is in days.js.
(function () {
  'use strict';
  var D = window.Days, $ = function (q) { return document.querySelector(q); };
  var NOW = D.today(), KEY = 'edx-days-countdowns';
  var SVG = 'http://www.w3.org/2000/svg';
  function el(tag, attrs, text) {
    var e = document.createElementNS(SVG, tag);
    Object.keys(attrs || {}).forEach(function (k) { e.setAttribute(k, attrs[k]); });
    if (text != null) e.textContent = text;
    return e;
  }
  function plural(n, w) { return n + ' ' + w + (n === 1 ? '' : 's'); }
  function toast(t) { var x = $('#toast'); x.textContent = t; x.hidden = false; clearTimeout(toast.t); toast.t = setTimeout(function () { x.hidden = true; }, 1800); }

  // ---------------------------------------------------------------- the year ring
  function angleOf(x) {
    var f = D.facts(x);
    return ((f.day_of_year - 0.5) / f.days_in_year) * 2 * Math.PI - Math.PI / 2;
  }
  function point(a, r) { return [120 + r * Math.cos(a), 120 + r * Math.sin(a)]; }
  function drawRing(marks) {
    var svg = $('#ring'), R = 92, p = D.yearProgress(NOW);
    svg.textContent = '';
    svg.appendChild(el('circle', { class: 'track', cx: 120, cy: 120, r: R }));
    var end = (p.day / p.days_in_year) * 2 * Math.PI - Math.PI / 2, s = point(-Math.PI / 2, R), e = point(end, R);
    svg.appendChild(el('path', { class: 'done', d: 'M' + s[0] + ' ' + s[1] + ' A' + R + ' ' + R + ' 0 ' + (p.percent > 50 ? 1 : 0) + ' 1 ' + e[0] + ' ' + e[1] }));
    for (var m = 1; m <= 12; m++) {
      var first = D.make(NOW.y, m, 1), a = ((D.facts(first).day_of_year - 1) / p.days_in_year) * 2 * Math.PI - Math.PI / 2;
      var t1 = point(a, R - 9), t2 = point(a, R + 9);
      svg.appendChild(el('line', { class: 'tick', x1: t1[0], y1: t1[1], x2: t2[0], y2: t2[1] }));
      var mid = D.make(NOW.y, m, 15), lp = point(angleOf(mid), R + 22);
      svg.appendChild(el('text', { class: 'mlabel', x: lp[0], y: lp[1] }, D.MONTH_NAMES[m - 1].slice(0, 3)));
    }
    (marks || []).forEach(function (mk) {
      if (mk.date.y !== NOW.y) return;
      var q = point(angleOf(mk.date), R);
      var c = el('circle', { class: 'mark', cx: q[0], cy: q[1], r: 5 });
      c.appendChild(el('title', {}, mk.name));
      svg.appendChild(c);
    });
    var n = point(end, R);
    svg.appendChild(el('circle', { class: 'now', cx: n[0], cy: n[1], r: 8 }));
    svg.appendChild(el('text', { class: 'pct', x: 120, y: 124 }, p.percent + '%'));
    svg.appendChild(el('text', { class: 'sub', x: 120, y: 146 }, 'of ' + p.year + ' done'));
    $('#ring-caption').textContent = 'Today is day ' + p.day + ' of ' + p.days_in_year + '. ' + plural(p.days_left, 'day') + ' left in ' + p.year + '.';
  }

  // ---------------------------------------------------------------- one date
  function relativeLine(x) {
    var g = D.diff(NOW, x);
    return g === 0 ? 'That’s today.' : g === 1 ? 'Tomorrow.' : g === -1 ? 'Yesterday.' : plural(Math.abs(g), 'day') + (g > 0 ? ' from now.' : ' ago.');
  }
  function readDate() {
    var text = $('#date-in').value, out = $('#result'), x = D.parseDate(text, NOW);
    out.textContent = '';
    if (!text.trim()) return;
    if (!x) {
      var bad = document.createElement('p'); bad.className = 'bad';
      bad.textContent = 'That isn’t a date I can read, or it isn’t a real one (like 31 April). Try "5 May 2020", "next friday" or "christmas".';
      out.appendChild(bad); return;
    }
    var f = D.facts(x);
    var h = document.createElement('p'); h.className = 'when'; h.textContent = D.format(x); out.appendChild(h);
    var g = document.createElement('p'); g.className = 'gap'; g.textContent = relativeLine(x); out.appendChild(g);
    var dl = document.createElement('dl'); dl.className = 'chips';
    [['Day of the year', f.day_of_year + ' of ' + f.days_in_year], ['Days before it', f.days_before], ['Days after it', f.days_after],
     ['Week', f.iso_week + (f.iso_week_year !== x.y ? ' of ' + f.iso_week_year : '')], ['Quarter', 'Q' + f.quarter],
     ['Leap year', f.leap_year ? 'Yes, 366 days' : 'No, 365 days'], ['Days in ' + D.MONTH_NAMES[x.m - 1], f.days_in_month]]
      .forEach(function (c) { var d = document.createElement('div'), dt = document.createElement('dt'), dd = document.createElement('dd'); dt.textContent = c[0]; dd.textContent = c[1]; d.append(dt, dd); dl.appendChild(d); });
    out.appendChild(dl);
    var bar = document.createElement('div'); bar.className = 'yearbar'; bar.setAttribute('aria-hidden', 'true');
    var fill = document.createElement('i'); fill.style.width = f.percent_of_year + '%'; bar.appendChild(fill); out.appendChild(bar);
    var pct = document.createElement('p'); pct.className = 'note'; pct.textContent = f.percent_of_year + '% of the way through ' + x.y + '.'; out.appendChild(pct);
    var share = document.createElement('button'); share.type = 'button'; share.className = 'btn btn-quiet btn-small share'; share.textContent = 'Copy a link to this';
    share.addEventListener('click', function () {
      var url = location.origin + location.pathname + '?d=' + encodeURIComponent(text.trim()) + '#read';
      (navigator.clipboard ? navigator.clipboard.writeText(url) : Promise.reject()).then(function () { toast('Link copied'); }, function () { toast(url); });
    });
    out.appendChild(share);
  }
  $('#date-in').addEventListener('input', readDate);
  document.querySelectorAll('.examples button').forEach(function (b) {
    b.addEventListener('click', function () { $('#date-in').value = b.textContent; readDate(); $('#date-in').focus(); });
  });

  // ---------------------------------------------------------------- between
  function readBetween() {
    var a = D.parseDate($('#from-in').value, NOW), b = D.parseDate($('#to-in').value, NOW), out = $('#between-out');
    out.textContent = '';
    if (!a || !b) {
      var p = document.createElement('p'); p.className = 'bad';
      p.textContent = !a && !b ? 'Type two dates.' : 'I can’t read the ' + (!a ? 'first' : 'second') + ' date yet.';
      out.appendChild(p); return;
    }
    var r = D.between(a, b);
    var h = document.createElement('p'); h.className = 'when'; h.textContent = plural(Math.abs(r.days), 'day'); out.appendChild(h);
    var g = document.createElement('p'); g.className = 'gap';
    g.textContent = plural(r.weeks, 'week') + ' and ' + plural(r.and_days, 'day') + ', ' + plural(Math.abs(r.weekdays), 'weekday') + ' (Monday to Friday)' + (r.days < 0 ? ', going backwards.' : '.');
    out.appendChild(g);
    var n = document.createElement('p'); n.className = 'note'; n.textContent = 'From ' + D.format(a) + ' to ' + D.format(b) + '. The first day counts, the last doesn’t.'; out.appendChild(n);
  }
  $('#from-in').addEventListener('input', readBetween);
  $('#to-in').addEventListener('input', readBetween);

  // ---------------------------------------------------------------- countdowns
  var PRESETS = [['Christmas', 'christmas'], ['Hogmanay', 'hogmanay'], ['Burns Night', 'burns night'], ['Easter', 'easter'], ['Halloween', 'halloween']];
  function load() { try { var v = JSON.parse(localStorage.getItem(KEY)); return Array.isArray(v) ? v : null; } catch (e) { return null; } }
  function store(v) { try { localStorage.setItem(KEY, JSON.stringify(v)); } catch (e) { toast('Your browser isn’t letting this page save.'); } }
  function list() { return load() || PRESETS.map(function (p) { return { name: p[0], text: p[1] }; }); }
  function resolve(item) {
    var x = D.parseDate(item.text, NOW);
    if (!x) return null;
    var yearly = D.diff(NOW, x) < 0 && !D.hasYear(item.text, NOW);
    if (yearly && /^easter\b/i.test(item.text.trim())) { var e = D.easter(NOW.y + 1); return { date: e, days: D.diff(NOW, e) }; }
    var u = D.until(x, NOW, yearly);
    return { date: D.parseIso(u.date), days: u.days };
  }
  function drawCountdowns() {
    var ol = $('#cd-list'), items = list(), marks = [];
    ol.textContent = '';
    items.map(function (it, i) { return { it: it, i: i, r: resolve(it) }; })
      .filter(function (x) { return x.r; })
      .sort(function (a, b) { return Math.abs(a.r.days) - Math.abs(b.r.days) + (a.r.days < 0) - (b.r.days < 0); })
      .forEach(function (x) {
        marks.push({ name: x.it.name, date: x.r.date });
        var li = document.createElement('li'); if (x.r.days === 0) li.className = 'today';
        var n = document.createElement('span'); n.className = 'n';
        n.textContent = x.r.days === 0 ? 'Today' : Math.abs(x.r.days);
        if (x.r.days !== 0) { var s = document.createElement('small'); s.textContent = (Math.abs(x.r.days) === 1 ? 'day' : 'days') + (x.r.days < 0 ? ' ago' : ''); n.appendChild(s); }
        var w = document.createElement('span'); w.className = 'what'; w.textContent = x.it.name;
        var o = document.createElement('span'); o.className = 'on'; o.textContent = D.format(x.r.date);
        var del = document.createElement('button'); del.type = 'button'; del.className = 'x'; del.textContent = '×'; del.setAttribute('aria-label', 'Remove ' + x.it.name);
        del.addEventListener('click', function () { var v = list(); v.splice(x.i, 1); store(v); drawCountdowns(); });
        li.append(n, w, o, del);
        ol.appendChild(li);
      });
    drawRing(marks);
  }
  $('#cd-date').addEventListener('input', function () {
    var x = D.parseDate(this.value, NOW);
    $('#cd-hint').textContent = !this.value.trim() ? '' : x ? 'That’s ' + D.format(x) + (D.hasYear(this.value, NOW) ? '.' : '. With no year it repeats every year.') : 'I can’t read that date yet.';
  });
  $('#cd-add').addEventListener('submit', function (e) {
    e.preventDefault();
    var name = $('#cd-name').value.trim(), text = $('#cd-date').value.trim();
    if (!name || !D.parseDate(text, NOW)) { $('#cd-hint').textContent = 'Give it a name and a date I can read.'; return; }
    var v = list(); v.push({ name: name, text: text }); store(v);
    $('#cd-name').value = ''; $('#cd-date').value = ''; $('#cd-hint').textContent = 'Added.';
    drawCountdowns();
  });

  // a shared link: ?d=next+friday
  var q = new URLSearchParams(location.search).get('d');
  if (q) $('#date-in').value = q.slice(0, 120);
  readDate(); readBetween(); drawCountdowns();
})();

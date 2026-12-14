// The website's date reading and counting against the Python package's answers: node --test test/*.test.js
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const D = require('../site/static/days.js');
const spec = (f) => path.join(__dirname, '..', 'spec', f);

test('reads every date in spec/parse-vectors.tsv the same as Python', () => {
  const lines = fs.readFileSync(spec('parse-vectors.tsv'), 'utf8').split('\n').filter((l) => l && !l.startsWith('#'));
  assert.ok(lines.length > 50);
  for (const line of lines) {
    const [text, today, want] = line.split('\t');
    const got = D.parseDate(text, D.parseIso(today));
    assert.equal(got ? D.iso(got) : 'none', want, text);
  }
});

const v = JSON.parse(fs.readFileSync(spec('count-vectors.json'), 'utf8'));

test('facts match Python for every date', () => {
  for (const f of v.facts) assert.deepEqual(D.facts(D.parseIso(f.date)), f, f.date);
});

test('gaps between dates match Python', () => {
  for (const b of v.between) {
    const { from, to, ...want } = b;
    assert.deepEqual(D.between(D.parseIso(from), D.parseIso(to)), want, from + ' to ' + to);
  }
});

test('countdowns match Python', () => {
  for (const u of v.until) {
    const { what, today, yearly, ...want } = u;
    assert.deepEqual(D.until(D.parseIso(what), D.parseIso(today), yearly), want, what + ' from ' + today);
  }
});

test('year progress matches Python', () => {
  for (const p of v.progress) assert.deepEqual(D.yearProgress({ y: p.year, m: 1, d: 1 }).year, p.year);
  for (const f of v.facts) {
    if (f.date.startsWith('9999')) continue;
    const p = D.yearProgress(D.parseIso(f.date));
    assert.equal(p.percent, f.percent_of_year, f.date);
    assert.equal(p.days_left, f.days_after, f.date);
  }
});

test('knows when text gives its own year', () => {
  const now = D.parseIso('2026-12-14');
  assert.ok(D.hasYear('5 May 2020', now));
  assert.ok(D.hasYear('christmas 2027', now));
  assert.ok(!D.hasYear('christmas', now));
  assert.ok(!D.hasYear('5 may', now));
  assert.ok(!D.hasYear('tomorrow', now));
});

const test = require('node:test');
const assert = require('node:assert/strict');
const { render, updateReadme } = require('./index');

test('renders 0%, 50%, and 100%', () => {
  const now = new Date('2026-01-01T00:00:00Z');
  assert.equal((render(0, now).match(/█/g) || []).length, 0);
  assert.equal((render(0.5, now).match(/█/g) || []).length, 15);
  assert.equal((render(1, now).match(/█/g) || []).length, 30);
});

test('preserves content outside markers', () => {
  const result = updateReadme('before\n<!-- PROGRESS:START -->\nold\n<!-- PROGRESS:END -->\nafter\n', 'new');
  assert.match(result, /^before\n/);
  assert.match(result, /after\n$/);
  assert.match(result, /START -->\nnew\n<!-- PROGRESS:END -->/);
});

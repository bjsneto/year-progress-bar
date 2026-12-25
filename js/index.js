const fs = require('node:fs');
const path = require('node:path');

const BAR_CAPACITY = 30;
const START_MARKER = '<!-- PROGRESS:START -->';
const END_MARKER = '<!-- PROGRESS:END -->';

function calculateProgress(now) {
  const year = now.getUTCFullYear();
  const start = Date.UTC(year, 0, 1);
  const end = Date.UTC(year, 11, 31, 23, 59, 59);
  return Math.max(0, Math.min(1, (now.getTime() - start) / 1000 / ((end - start) / 1000)));
}

function formatTimestamp(now) {
  const parts = new Intl.DateTimeFormat('en-US', {
    timeZone: 'UTC', weekday: 'short', day: '2-digit', month: 'short',
    year: 'numeric', hour: '2-digit', minute: '2-digit', second: '2-digit',
    hour12: false
  }).formatToParts(now).reduce((result, part) => {
    result[part.type] = part.value;
    return result;
  }, {});
  return `${parts.weekday}, ${parts.day} ${parts.month} ${parts.year} ${parts.hour}:${parts.minute}:${parts.second}`;
}

function render(progress, now) {
  progress = Math.max(0, Math.min(1, progress));
  const filled = Math.floor(progress * BAR_CAPACITY);
  const bar = '█'.repeat(filled) + '▁'.repeat(BAR_CAPACITY - filled);
  return `{ ${bar} } ${(progress * 100).toFixed(2)}% — ${formatTimestamp(now)} GMT`;
}

function updateReadme(existing, block) {
  const generated = `${START_MARKER}\n${block}\n${END_MARKER}`;
  if (!existing) return `# Year Progress Bar — JavaScript\n\n${generated}\n`;
  const start = existing.indexOf(START_MARKER);
  const end = existing.indexOf(END_MARKER);
  if (start >= 0 && end >= start) return existing.slice(0, start) + generated + existing.slice(end + END_MARKER.length);
  return `${existing.replace(/\r?\n?$/, '')}\n\n${generated}\n`;
}

function main(args = process.argv.slice(2)) {
  const target = args[0] || process.env.README_PATH || 'js/README.md';
  const now = new Date();
  const block = render(calculateProgress(now), now);
  const existing = fs.existsSync(target) ? fs.readFileSync(target, 'utf8') : '';
  fs.mkdirSync(path.dirname(path.resolve(target)), { recursive: true });
  fs.writeFileSync(target, updateReadme(existing, block), 'utf8');
  console.log(block);
}

if (require.main === module) main();
module.exports = { calculateProgress, render, updateReadme };

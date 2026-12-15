const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..');
const inputs = {
  'index.html': 'text/html; charset=utf-8',
  'app.js': 'text/javascript; charset=utf-8',
  'words.js': 'text/javascript; charset=utf-8',
  'styles.css': 'text/css; charset=utf-8',
  'orbit-hero.jpg': 'image/jpeg',
  'astronaut.jpg': 'image/jpeg',
};
const assets = {};
for (const [file, type] of Object.entries(inputs)) {
  const binary = file.endsWith('.jpg');
  const encoding = binary ? 'base64' : 'utf8';
  assets['/' + file] = [type, fs.readFileSync(path.join(root, 'dist', file), encoding), binary];
}
const output = path.join(root, 'dist', 'server');
fs.mkdirSync(output, { recursive: true });
const routes = fs.readFileSync(path.join(__dirname, 'index.js'), 'utf8');
fs.writeFileSync(path.join(output, 'index.js'), 'const assets = ' + JSON.stringify(assets) + ';\n' + routes);

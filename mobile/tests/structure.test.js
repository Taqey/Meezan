const fs = require('node:fs');
const path = require('node:path');

const src = path.join(__dirname, '..', 'src');
const files = (dir) => fs.readdirSync(dir, { withFileTypes: true }).flatMap((e) => (e.isDirectory() ? files(path.join(dir, e.name)) : /\.tsx?$/.test(e.name) ? [path.join(dir, e.name)] : []));
const all = files(src).map((file) => ({ name: path.relative(src, file).replace(/\\/g, '/'), text: fs.readFileSync(file, 'utf8') }));

describe('structure', () => {
  it('never lets a feature import another feature', () => {
    const bad = all.filter((f) => f.name.startsWith('features/')).flatMap((f) => [...f.text.matchAll(/@\/features\/([\w-]+)/g)].filter((m) => m[1] !== f.name.split('/')[1]).map((m) => `${f.name} -> ${m[1]}`));
    expect(bad).toEqual([]);
  });

  it('keeps shared code free of features and routes', () => {
    expect(all.filter((f) => /^(components|lib|providers)\//.test(f.name) && /@\/(features|app)\//.test(f.text)).map((f) => f.name)).toEqual([]);
  });

  it('keeps words in the dictionary and colours in the palette', () => {
    const screens = all.filter((f) => /^(features|components|app)\//.test(f.name));
    expect(screens.filter((f) => /[\u0600-\u06FF]/.test(f.text.replace(/[،٠-٩؟]/g, ''))).map((f) => f.name)).toEqual([]);
    const drawn = ['components/ui/SunMoonSwitch.tsx', 'features/auth/components/GoogleBtn.tsx'];
    expect(screens.filter((f) => /#[0-9a-fA-F]{6}\b/.test(f.text) && !drawn.includes(f.name)).map((f) => f.name)).toEqual([]);
  });

  // The session guard lives in (app)/_layout: a route placed beside the groups would skip it.
  it('keeps every page inside the signed-in or the signed-out group', () => {
    expect(fs.readdirSync(path.join(src, 'app')).sort()).toEqual(['(app)', '(auth)', '_layout.tsx', 'index.tsx']);
  });

  it('has a route for every page listed with the tools', () => {
    const list = all.find((f) => f.name === 'features/decisions/hooks/toolList.ts').text;
    const pages = [...list.matchAll(/href: '\/([\w-]+)'/g)].map((m) => m[1]);
    expect(pages).toHaveLength(4);
    expect(pages.filter((page) => !all.some((f) => f.name === `app/(app)/${page}.tsx`))).toEqual([]);
  });

  it('calls the server only through the API client', () => {
    expect(all.filter((f) => /\bfetch\(/.test(f.text) && f.name !== 'lib/api/httpTransport.ts').map((f) => f.name)).toEqual([]);
  });
});

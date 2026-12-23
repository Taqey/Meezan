const { defineConfig } = require('eslint/config');
const expo = require('eslint-config-expo/flat');
const fs = require('node:fs');
const path = require('node:path');

const features = fs.readdirSync(path.join(__dirname, 'src', 'features'));

/** Imports flow components/ui and lib, then features, then app. A feature never imports another one. */
const boundaries = features.map((name) => ({
  files: [`src/features/${name}/**/*.{ts,tsx}`],
  rules: {
    'no-restricted-imports': ['error', {
      patterns: [
        { regex: `^@/features/(?!${name}/)`, message: 'Features do not import each other. Compose at app level or move the shared part down.' },
        { regex: '^@/app/', message: 'Features do not import routes.' },
      ],
    }],
  },
}));

module.exports = defineConfig([
  expo,
  {
    files: ['**/*.{ts,tsx}'],
    rules: { '@typescript-eslint/no-explicit-any': 'error' },
  },
  {
    files: ['src/components/**/*.{ts,tsx}', 'src/lib/**/*.{ts,tsx}', 'src/providers/**/*.{ts,tsx}'],
    rules: {
      'no-restricted-imports': ['error', { patterns: [{ regex: '^@/(features|app)/', message: 'Shared code does not import features or routes.' }] }],
    },
  },
  ...boundaries,
  { ignores: ['dist*', '.expo'] },
]);

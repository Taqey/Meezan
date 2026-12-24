/** pnpm keeps packages under .pnpm, so the ignore list looks past that folder. */
module.exports = {
  preset: 'jest-expo',
  resolver: 'react-native-reanimated/jest/resolver.js',
  setupFiles: ['./tests/setup.ts'],
  testMatch: ['**/tests/**/*.test.[jt]s?(x)'],
  moduleNameMapper: { '^@/(.*)$': '<rootDir>/src/$1' },
  transformIgnorePatterns: ['/node_modules/(?!(.pnpm|((jest-)?react-native|@react-native(-community)?|expo(nent)?|@expo(nent)?/.*|@expo-google-fonts/.*|react-navigation|@react-navigation/.*|react-native-svg|@meezan/.*|react-native-.*)))'],
};

/* The app runs against the mock server in tests. */
process.env.EXPO_PUBLIC_API = 'mock';

jest.mock('react-native-reanimated', () => {
  const mock = jest.requireActual('react-native-reanimated/mock') as Record<string, unknown>;
  return { ...mock, useReducedMotion: jest.fn(() => true) };
});
jest.mock('expo-sqlite/kv-store', () => {
  const store = new Map<string, string>();
  return { __esModule: true, default: { getItemSync: (k: string) => store.get(k) ?? null, setItemSync: (k: string, v: string) => void store.set(k, v), removeItemSync: (k: string) => void store.delete(k) } };
});
jest.mock('expo-sqlite', () => {
  // A tiny stand-in for the one table the app uses.
  const rows = new Map<string, unknown[]>();
  return {
    openDatabaseSync: () => ({
      execSync: () => undefined,
      getAllSync: (_sql: string, user: string) => [...rows.values()].filter((r) => r[1] === user).map(([client_id, , amount, category_id, on_day, note]) => ({ client_id, amount, category_id, on_day, note })),
      runSync: (sql: string, ...args: unknown[]) => { if (sql.startsWith('INSERT')) rows.set(String(args[0]), args); else if (sql.includes('client_id = ?')) rows.delete(String(args[0])); else rows.forEach((r, k) => { if (r[1] === args[0]) rows.delete(k); }); },
    }),
  };
});
jest.mock('expo-secure-store', () => {
  const store = new Map<string, string>();
  return { WHEN_UNLOCKED_THIS_DEVICE_ONLY: 1, getItemAsync: async (k: string) => store.get(k) ?? null, setItemAsync: async (k: string, v: string) => void store.set(k, v), deleteItemAsync: async (k: string) => void store.delete(k) };
});

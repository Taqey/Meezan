/** The web target is for development only: secrets last as long as the tab. */
export const secureStorage = {
  get: async (key: string): Promise<string | null> => globalThis.sessionStorage?.getItem(key) ?? null,
  set: async (key: string, value: string): Promise<void> => globalThis.sessionStorage?.setItem(key, value),
  remove: async (key: string): Promise<void> => globalThis.sessionStorage?.removeItem(key),
};

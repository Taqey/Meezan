import * as SecureStore from 'expo-secure-store';

/** Secrets: tokens and the lock code. Encrypted by the phone. */
export const secureStorage = {
  get: (key: string): Promise<string | null> => SecureStore.getItemAsync(key),
  set: (key: string, value: string): Promise<void> => SecureStore.setItemAsync(key, value, { keychainAccessible: SecureStore.WHEN_UNLOCKED_THIS_DEVICE_ONLY }),
  remove: (key: string): Promise<void> => SecureStore.deleteItemAsync(key),
};

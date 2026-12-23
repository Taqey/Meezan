import * as Haptics from 'expo-haptics';
import { Platform } from 'react-native';

/** A light tick on every choice. Silent where the phone has no motor. */
export function buzz(): void {
  if (Platform.OS !== 'web') void Haptics.selectionAsync().catch(() => undefined);
}

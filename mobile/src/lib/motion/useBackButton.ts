import { useEffect } from 'react';
import { BackHandler, Platform } from 'react-native';

/** Android's back button does what the back arrow of the screen does. */
export function useBackButton(onBack: () => void, active = true): void {
  useEffect(() => {
    if (!active || Platform.OS === 'web') return;
    const listener = BackHandler.addEventListener('hardwareBackPress', () => { onBack(); return true; });
    return () => listener.remove();
  }, [active, onBack]);
}

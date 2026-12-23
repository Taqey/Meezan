import { useWindowDimensions } from 'react-native';

/** Short phones get smaller keys and titles so the main action never leaves the screen. */
export function useShort(): boolean {
  return useWindowDimensions().height < 690;
}

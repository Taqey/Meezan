import type { ReactNode } from 'react';
import { View } from 'react-native';

export function ChipLine({ children }: { children: ReactNode }) {
  return <View accessibilityRole="radiogroup" style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8 }}>{children}</View>;
}

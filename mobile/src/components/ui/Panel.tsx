import type { ReactNode } from 'react';
import { View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import { useTheme } from '@/providers/useTheme';

/** The one dark box of a screen, for the number that matters. */
export function Panel({ children, style }: { children: ReactNode; style?: StyleProp<ViewStyle> }) {
  const { c } = useTheme();
  return <View style={[{ borderRadius: 28, backgroundColor: c.panel, paddingHorizontal: 20, paddingVertical: 16, marginTop: 14 }, style]}>{children}</View>;
}

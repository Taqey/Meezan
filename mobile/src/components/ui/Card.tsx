import type { ReactNode } from 'react';
import { View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import { useTheme } from '@/providers/useTheme';

export function Card({ children, style }: { children: ReactNode; style?: StyleProp<ViewStyle> }) {
  const { c } = useTheme();
  return <View style={[{ borderRadius: 24, backgroundColor: c.surface, paddingHorizontal: 16, paddingVertical: 12, marginTop: 12 }, style]}>{children}</View>;
}

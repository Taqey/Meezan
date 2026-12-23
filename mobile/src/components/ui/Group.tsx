import { Children } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

/** Rows in one soft box with a thin line between them. */
export function Group({ children, style, surface = 'surface' }: { children: ReactNode; style?: StyleProp<ViewStyle>; surface?: keyof Palette }) {
  const { c } = useTheme();
  return (
    <View style={[{ borderRadius: 22, backgroundColor: c[surface], overflow: 'hidden' }, style]}>
      {Children.toArray(children).map((child, i) => <View key={i} style={i ? { borderTopWidth: 1, borderTopColor: c.separator } : undefined}>{child}</View>)}
    </View>
  );
}

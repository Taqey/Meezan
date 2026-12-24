import { Text, View } from 'react-native';
import type { TextProps, TextStyle, ViewStyle } from 'react-native';
import { fonts } from '@/lib/theme/fonts';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

export interface TxtProps extends TextProps {
  size?: number;
  weight?: keyof typeof fonts;
  color?: keyof Palette;
  align?: 'start' | 'center' | 'end';
  /** Line height as a multiple of the size. */
  line?: number;
  underline?: boolean;
}

/** All text goes through here: family, size, colour token and direction-aware alignment. */
export function Txt({ size = 17, weight = 'medium', color = 'text', align = 'start', line, underline, style, ...rest }: TxtProps) {
  const { c } = useTheme();
  const base: TextStyle = {
    fontFamily: fonts[weight],
    fontSize: size,
    lineHeight: Math.round(size * (line ?? (weight === 'display' ? 1.4 : 1.5))),
    color: c[color],
    textAlign: align as TextStyle['textAlign'],
    fontVariant: weight === 'display' ? undefined : ['tabular-nums'],
  };
  const text = <Text maxFontSizeMultiplier={1.3} {...rest} style={[base, underline ? null : style]} />;
  if (!underline) return text;
  // Native underlines cut through Arabic letters, so the line is drawn under the text instead.
  return <View style={[{ alignSelf: align === 'center' ? 'center' : 'flex-start', borderBottomWidth: 1.5, borderBottomColor: c[color], paddingBottom: 1 }, style as ViewStyle]}>{text}</View>;
}

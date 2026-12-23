import type { StyleProp, TextStyle } from 'react-native';
import { Txt } from './Txt';

/** The small title above a group. */
export function Heading({ title, style, size = 16 }: { title: string; style?: StyleProp<TextStyle>; size?: number }) {
  return <Txt accessibilityRole="header" size={size} weight="display" style={[{ marginTop: 20, marginBottom: 8, marginHorizontal: 4 }, style]}>{title}</Txt>;
}

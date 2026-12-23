import type { StyleProp, TextStyle } from 'react-native';
import { Txt } from './Txt';

export function Hint({ text, style, center }: { text: string; style?: StyleProp<TextStyle>; center?: boolean }) {
  return <Txt size={14.5} color="muted" line={1.45} align={center ? 'center' : 'start'} style={[{ marginTop: 10 }, style]}>{text}</Txt>;
}

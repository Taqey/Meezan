import { View } from 'react-native';
import type { ViewProps } from 'react-native';

/** Charts, number pads and moving parts that are laid out left to right in both languages. */
export function Ltr({ style, ...rest }: ViewProps) {
  return <View {...{ dir: 'ltr' }} {...rest} style={[{ direction: 'ltr' }, style]} />;
}

import { View } from 'react-native';
import Svg, { Defs, LinearGradient, Rect, Stop } from 'react-native-svg';

/** Content fades out under a pinned footer instead of being cut. */
export function FadeEdge({ color, height = 18 }: { color: string; height?: number }) {
  const id = `edge${color.slice(1)}`;
  return (
    <View pointerEvents="none" style={{ position: 'absolute', top: -height, start: 0, end: 0, height }}>
      <Svg width="100%" height={height}>
        <Defs>
          <LinearGradient id={id} x1="0" y1="0" x2="0" y2="1">
            <Stop offset="0" stopColor={color} stopOpacity="0" />
            <Stop offset="1" stopColor={color} stopOpacity="1" />
          </LinearGradient>
        </Defs>
        <Rect width="100%" height={height} fill={`url(#${id})`} />
      </Svg>
    </View>
  );
}

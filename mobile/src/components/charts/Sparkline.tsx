import { useState } from 'react';
import { View } from 'react-native';
import Svg, { Circle, Path } from 'react-native-svg';
import { useTheme } from '@/providers/useTheme';
import { scale } from './scale';
import { TwoTone } from './TwoTone';

const HEIGHT = 54;

/** Months at a glance, against their average. */
export function Sparkline({ values }: { values: readonly number[] }) {
  const { c } = useTheme();
  const [width, setWidth] = useState(0);
  const past = values.slice(0, -1).filter((v) => v > 0);
  const last = values[values.length - 1] ?? 0;
  const average = past.length ? past.reduce((a, b) => a + b, 0) / past.length : last;
  const g = scale(values, width || 1, HEIGHT, { left: 6, right: 7, top: 6, bottom: 6 });
  return (
    <View aria-hidden {...{ dir: 'ltr' }} onLayout={(e) => setWidth(e.nativeEvent.layout.width)} style={{ height: HEIGHT, marginTop: 8, direction: 'ltr' }}>
      {width > 0 ? (
        <Svg width={width} height={HEIGHT}>
          <Path d={`M0 ${g.y(average)}H${width}`} stroke={c.placeholder} strokeWidth={1.5} strokeDasharray="6 4" />
          <TwoTone scale={g} values={values} average={average} width={width} height={HEIGHT} />
          <Circle cx={g.x(values.length - 1)} cy={g.y(last)} r={5} fill={last > average ? c.red : c.green} stroke={c.surface} strokeWidth={2} />
        </Svg>
      ) : null}
    </View>
  );
}

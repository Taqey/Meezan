import { View } from 'react-native';
import Svg, { Circle, Defs, G, Mask, Path, Rect } from 'react-native-svg';
import { useTween } from '@/lib/motion/useTween';
import { mix } from '@/lib/theme/mix';

const SKY = { day: '#BFE1FB', night: '#26305A', sun: '#F7A416', moon: '#F3EFD8', cloud: '#FFFFFF' };

/** The sun travels across the sky and becomes a moon. */
export function SunMoonSwitch({ dark }: { dark: boolean }) {
  const e = useTween(String(dark), 700);
  const night = dark ? e : 1 - e;
  const x = 24 + 44 * night;
  const bite = { x: x + 24 - 19 * night, y: 24 - 20 + 16.5 * night };
  return (
    <View aria-hidden {...{ dir: 'ltr' }} style={{ width: 92, height: 48, borderRadius: 48, overflow: 'hidden', direction: 'ltr' }}>
      <Svg width={92} height={48} viewBox="0 0 92 48">
        <Rect width={92} height={48} fill={mix(SKY.night, SKY.day, night)} />
        <G opacity={Math.max(0, night * 2 - 1)}><Path fill={SKY.moon} d="M22 10l1.2 2.8L26 14l-2.8 1.2L22 18l-1.2-2.8L18 14l2.8-1.2zM34 26l.9 2.1 2.1.9-2.1.9-.9 2.1-.9-2.1-2.1-.9 2.1-.9zM16 30l.8 1.7 1.7.8-1.7.8-.8 1.7-.8-1.7-1.7-.8 1.7-.8z" /></G>
        <G opacity={1 - night} transform={`translate(${30 * night} 0)`}><Path fill={SKY.cloud} d="M52 36a5 5 0 0 1 1-9.9 7 7 0 0 1 13.3 1.3A4.5 4.5 0 0 1 66 36z" /></G>
        <G opacity={Math.max(0, 1 - night * 1.6)}>{Array.from({ length: 8 }, (_, i) => {
          const angle = ((i * 45 + 120 * night) * Math.PI) / 180;
          const [near, far] = [12 - 5 * night, 16.5 - 5 * night];
          return <Path key={i} stroke={SKY.sun} strokeWidth={3} strokeLinecap="round" d={`M${x + near * Math.sin(angle)} ${24 - near * Math.cos(angle)}L${x + far * Math.sin(angle)} ${24 - far * Math.cos(angle)}`} />;
        })}</G>
        <Defs><Mask id="moon"><Rect width={92} height={48} fill="#fff" /><Circle cx={bite.x} cy={bite.y} r={10.5} fill="#000" /></Mask></Defs>
        <Circle cx={x} cy={24} r={8.5 * (1 + 0.45 * night)} fill={mix(SKY.moon, SKY.sun, night)} mask="url(#moon)" />
      </Svg>
    </View>
  );
}

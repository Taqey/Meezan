import type { Gender } from '@meezan/core/contracts/account/Gender';
import Svg, { Circle, ClipPath, Defs, G, Path } from 'react-native-svg';
import { useTheme } from '@/providers/useTheme';

/** Drawn from the back to the front. "skin", "shade", "hair", "shirt" and "collar" are the only colours. */
const PARTS: Record<Gender, readonly (readonly ['skin' | 'shade' | 'hair' | 'shirt' | 'collar', string])[]> = {
  male: [
    ['shirt', 'M22 204c0-34 22-52 52-58l26 10 26-10c30 6 52 24 52 58z'],
    ['shade', 'M82 118h36v28c0 10-8 18-18 18s-18-8-18-18z'],
    ['skin', 'M65 87c-6-2-10 2-9 9s6 13 13 11zM135 87c6-2 10 2 9 9s-6 13-13 11z'],
    ['skin', 'M63 74c0 36 14 62 37 62s37-26 37-62c0-12-14-22-37-22s-37 10-37 22z'],
    ['hair', 'M62 92c-7-36 6-58 40-58 31 0 43 22 36 58-4-3-5-11-6-19-11 2-23-1-32-8-8 6-21 9-31 8-1 8-3 16-7 19z'],
    ['collar', 'M74 146l26 24-14 14-20-34zM126 146l-26 24 14 14 20-34z'],
  ],
  female: [
    ['hair', 'M55 80c0-30 18-48 46-48s45 19 45 50c0 28 5 42 10 54 5 11-3 19-15 19H59c-12 0-20-8-15-19 6-13 11-28 11-56z'],
    ['shirt', 'M26 204c0-32 20-48 50-54l24 8 24-8c30 6 50 22 50 54z'],
    ['shade', 'M84 118h32v30c0 10-7 19-16 19s-16-9-16-19z'],
    ['skin', 'M67 82c0 31 13 54 33 54s33-23 33-54c0-16-10-28-33-28S67 66 67 82z'],
    ['hair', 'M64 96c-3-32 10-50 34-52 6 16 20 25 36 28 1 9 1 17 2 24 6-36-6-58-36-58-32 0-44 24-36 58z'],
  ],
};

/** A plain portrait without a face, in the colours of the app. */
export function Portrait({ gender, size }: { gender: Gender; size: number }) {
  const { c } = useTheme();
  const color = { skin: c.skin, shade: c.skinShade, hair: c.hair, shirt: c.positive, collar: c.knob };
  const id = `portrait-${gender}`;
  return (
    <Svg width={size} height={size} viewBox="0 0 200 200">
      <Defs><ClipPath id={id}><Circle cx={100} cy={100} r={98} /></ClipPath></Defs>
      <Circle cx={100} cy={100} r={98} fill={c.accentSoft} />
      <G clipPath={`url(#${id})`}>{PARTS[gender].map(([part, d]) => <Path key={d} d={d} fill={color[part]} />)}</G>
    </Svg>
  );
}

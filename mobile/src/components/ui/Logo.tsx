import { Image, View } from 'react-native';
import { logoFiles } from '@/lib/logos/logoFiles';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

/** The key of a logo path from the server: "/logos/stocks/ABUK.png" becomes "stocks/ABUK". */
const keyOf = (path: string) => path.replace(/^.*logos\//, '').replace(/^\//, '').replace(/\.\w+$/, '');

/** Company or manager logo. Without one, the first letter of the name. */
export function Logo({ path, name, size = 40 }: { path?: string; name: string; size?: number }) {
  const { c } = useTheme();
  const file = path ? logoFiles[keyOf(path)] : undefined;
  const shape = { width: size, height: size, borderRadius: size * 0.28, overflow: 'hidden' } as const;
  if (file !== undefined) return <View aria-hidden style={[shape, { backgroundColor: c.logoBack }]}><Image source={file} resizeMode="contain" style={{ width: size, height: size }} accessibilityIgnoresInvertColors /></View>;
  return <View aria-hidden style={[shape, { backgroundColor: c.fieldFocus, alignItems: 'center', justifyContent: 'center' }]}><Txt size={size * 0.42} weight="display" align="center">{[...name.trim()][0] ?? '?'}</Txt></View>;
}

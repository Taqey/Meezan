import { Image, View } from 'react-native';
import type { ImageSourcePropType } from 'react-native';
import { FadeEdge } from '@/components/ui/FadeEdge';
import { useTheme } from '@/providers/useTheme';

/** A phone showing a real screen of the app; its lower part fades into the page. */
export function PhoneFrame({ source }: { source: ImageSourcePropType }) {
  const { c } = useTheme();
  return (
    <View aria-hidden pointerEvents="none" style={{ flex: 1, minHeight: 150, marginTop: 18, alignItems: 'center', overflow: 'hidden' }}>
      <View style={{ marginTop: 4, width: 286, height: 600, borderRadius: 44, padding: 9, backgroundColor: c.phone, boxShadow: `0 0 0 2px ${c.phoneEdge}, 0 30px 60px -20px ${c.shadow}` }}>
        <View style={{ flex: 1, borderRadius: 36, overflow: 'hidden', backgroundColor: c.bg }}>
          <Image source={source} resizeMode="cover" style={{ width: 268, height: 582 }} />
          <View style={{ position: 'absolute', top: 9, alignSelf: 'center', width: 11, height: 11, borderRadius: 11, backgroundColor: c.phone }} />
        </View>
      </View>
      <View style={{ position: 'absolute', bottom: 0, start: 0, end: 0, height: 0 }}><FadeEdge color={c.bg} height={120} /></View>
    </View>
  );
}

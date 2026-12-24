import { router } from 'expo-router';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { TourSpot } from '@/components/tour/TourSpot';
import { Icon } from '@/components/ui/icons/Icon';
import type { IconName } from '@/components/ui/icons/iconPaths';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** The dark zone of home with the month, notices and account. */
export function HomeTop({ title, hasNotices, children }: { title: string; hasNotices: boolean; children: ReactNode }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const edge = useSafeAreaInsets();
  const round = (icon: IconName, label: string, to: '/notices' | '/profile', dot?: boolean) => (
    <Tap onPress={() => router.push(to)} label={label} ripple="onPanel" scale={0.9} testID={to.slice(1)} style={{ width: 48, height: 48, borderRadius: 24, alignItems: 'center', justifyContent: 'center', backgroundColor: c.panelButton }}>
      <Icon name={icon} size={24} color="onPanel" />
      {dot ? <View style={{ position: 'absolute', top: 9, end: 10, width: 10, height: 10, borderRadius: 10, backgroundColor: c.figureDown, borderWidth: 2, borderColor: c.panel }} /> : null}
    </Tap>
  );
  return (
    <View style={{ backgroundColor: c.panel, borderBottomLeftRadius: 36, borderBottomRightRadius: 36, paddingTop: edge.top + 2, paddingHorizontal: 24, paddingBottom: 24, marginBottom: 16 }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', minHeight: 52, marginBottom: 2 }}>
        <Txt accessibilityRole="header" size={22} weight="display" color="onPanel" style={{ flex: 1 }}>{title}</Txt>
        <TourSpot name="account" style={{ flexDirection: 'row', gap: 10 }}>{round('bell', t('home.notices'), '/notices', hasNotices)}{round('user', t('home.account'), '/profile')}</TourSpot>
      </View>
      {children}
    </View>
  );
}

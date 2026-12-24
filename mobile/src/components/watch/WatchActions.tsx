import { router } from 'expo-router';
import { View } from 'react-native';
import { isolateName } from '@/lib/i18n/isolateName';
import { useFavourites } from '@/lib/watch/useFavourites';
import type { Watched } from '@/lib/watch/useFavourites';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Icon } from '../ui/icons/Icon';
import { Tap } from '../ui/Tap';

const ROUND = { width: 46, height: 46, borderRadius: 46, alignItems: 'center', justifyContent: 'center' } as const;

/** Save it, or ask for an alert about it. A fund is watched by its price only, so one without a price has no bell. */
export function WatchActions({ item }: { item: Watched }) {
  const { t } = useLocale();
  const { c } = useTheme();
  const { has, toggle, query } = useFavourites();
  const on = has(item.kind, item.code);
  const name = isolateName(item.name);
  return (
    <View style={{ flexDirection: 'row', gap: 8 }}>
      {item.kind === 'fund' && item.price === undefined ? null : <Tap testID="alert" label={t('alerts.for', { name })} onPress={() => router.push({ pathname: '/markets/alert', params: { kind: item.kind, code: item.code } })} style={{ ...ROUND, backgroundColor: c.field }}><Icon name="bell" size={22} /></Tap>}
      <Tap testID="favourite" disabled={!query.data} label={t(on ? 'favourites.remove' : 'favourites.add', { name })} state={{ selected: on }} onPress={() => toggle(item)} style={{ ...ROUND, backgroundColor: on ? c.accent : c.field }}><Icon name="star" size={22} color={on ? 'onAccent' : 'text'} /></Tap>
    </View>
  );
}

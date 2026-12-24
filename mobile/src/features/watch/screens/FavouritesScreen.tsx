import type { AlertDto } from '@meezan/core/contracts/account/AlertDto';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Change } from '@/components/ui/Change';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Load } from '@/components/ui/Load';
import { Logo } from '@/components/ui/Logo';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Toggle } from '@/components/ui/Toggle';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { goBack } from '@/lib/nav/goBack';
import { useFavourites } from '@/lib/watch/useFavourites';
import { useLocale } from '@/providers/useLocale';
import { useAlerts } from '../hooks/useAlerts';
import { useAlertText } from '../hooks/useAlertText';

/** Fund prices can be weeks old and this list carries no date, so only stocks show a change. */
export function FavouritesScreen() {
  const { t } = useLocale();
  const favourites = useFavourites();
  const alerts = useAlerts();
  const words = useAlertText();
  const [open, setOpen] = useState<number | null>(null);
  const [shown, setShown] = useState<AlertDto | null>(null);
  const live = alerts.query.data?.find((x) => x.id === open);
  if (live && live !== shown) setShown(live);
  return (
    <Screen testID="favourites-page" header={<Header onBack={goBack} />}>
      <Title title={t('favourites.title')} />
      <View>
        <Heading title={t('favourites.saved')} />
        <Load query={favourites.query}>{(list) => (list.length ? (
          <Group>{list.map((x) => (
            <Row
              key={`${x.kind}${x.code}`} testID={`saved-${x.code}`} tall icon={<Logo path={x.logo} name={x.kind === 'stock' ? x.code : x.name} />} title={x.name} note={x.code} chevron={false}
              onPress={() => router.push(x.kind === 'stock' ? `/markets/stocks/${x.code}` : `/markets/funds/${x.code}`)}
              end={<View style={{ flexShrink: 0, alignItems: 'flex-end' }}><Txt size={16} weight="semibold" align="end" line={1.4}>{x.price === undefined ? '—' : formatNumber(x.price)}</Txt>{x.kind === 'stock' ? <Change value={x.changePct} /> : null}</View>}
            />
          ))}</Group>
        ) : <View style={{ gap: 14 }}><Txt>{t('favourites.none')}</Txt><Btn testID="open-stocks" title={t('favourites.open')} onPress={() => router.push('/markets/stocks/list')} /></View>)}</Load>
      </View>
      <View>
        <Heading title={t('alerts.title')} />
        <Load query={alerts.query}>{(list) => (list.length
          ? <Group>{list.map((x) => <Row key={x.id} testID={`alert-${x.code}`} title={x.name} note={words(x)} value={t(x.isOn ? 'profile.on' : 'profile.off')} onPress={() => setOpen(x.id)} />)}</Group>
          : <Txt>{t('alerts.none')}</Txt>)}</Load>
      </View>
      <Hint text={t('markets.studyLong')} />
      <BottomSheet open={!!live} onClose={() => setOpen(null)} title={shown?.name ?? ''} footer={<Btn testID="alert-delete" kind="danger" title={t('alerts.delete')} onPress={() => { if (live) { setOpen(null); alerts.remove(live.id); } }} />}>
        {shown ? <Group><Toggle testID="alert-on" title={t('alerts.on')} note={words(shown)} on={shown.isOn} onChange={(on) => alerts.turn(shown.id, on)} /></Group> : null}
      </BottomSheet>
    </Screen>
  );
}

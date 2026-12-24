import { router } from 'expo-router';
import { View } from 'react-native';
import { Treemap } from '@/components/charts/Treemap';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { IconTile } from '@/components/ui/icons/IconTile';
import { ListBones } from '@/components/ui/ListBones';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { ViewSwitch } from '../components/ViewSwitch';
import { useMarketView } from '../hooks/marketViewStore';
import { useMap, useSectors } from '../hooks/useMarket';

export function SectorsScreen() {
  const { t } = useLocale();
  const { map, set } = useMarketView();
  const sectors = useSectors();
  const tiles = useMap('sectors', map);
  const open = (id: string | number) => router.push({ pathname: '/markets/stocks/list', params: { sectorId: String(id) } });
  return (
    <Screen header={<Header onBack={goBack} />}>
      <Title title={t('stocks.sectors')} />
      <ViewSwitch />
      <View>
        {map
          ? <Load query={tiles} bones={<ListBones rows={7} />}>{(list) => <Treemap tiles={list} lead="name" onPress={open} onRest={() => set(false)} />}</Load>
          : <Load query={sectors} bones={<ListBones rows={9} />}>{(list) => <Group>{[...list].sort((a, b) => b.stocks - a.stocks).map((s) => <Row key={s.id} tall testID={`sector-${s.id}`} icon={<IconTile name={s.icon} />} title={s.name} value={String(s.stocks)} onPress={() => open(s.id)} />)}</Group>}</Load>}
      </View>
    </Screen>
  );
}

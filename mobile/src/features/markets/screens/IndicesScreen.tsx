import { router } from 'expo-router';
import { View } from 'react-native';
import { Treemap } from '@/components/charts/Treemap';
import { Change } from '@/components/ui/Change';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { ViewSwitch } from '../components/ViewSwitch';
import { indexName } from '../hooks/indexName';
import { useMarketView } from '../hooks/marketViewStore';
import { useIndices, useMap } from '../hooks/useMarket';

export function IndicesScreen() {
  const { t } = useLocale();
  const { map, set } = useMarketView();
  const indices = useIndices();
  const tiles = useMap('indices', map);
  const open = (code: string) => router.push({ pathname: '/markets/stocks/list', params: { index: code } });
  return (
    <Screen header={<Header onBack={goBack} />}>
      <Title title={t('markets.indices')} />
      <ViewSwitch />
      <View>
        {map
          ? <Load query={tiles}>{(list) => <Treemap tiles={list} lead="key" leadOf={(x) => indexName(x.key, x.name)} onPress={open} onRest={() => set(false)} />}</Load>
          : <Load query={indices}>{(list) => <Group>{list.map((i) => { const name = indexName(i.code, i.name); return <Row key={i.code} tall testID={`index-${i.code}`} icon={<IconTile label={name.match(/\d+/)?.[0] ?? [...name][0]} />} title={name} end={<Change value={i.changePct} />} onPress={() => open(i.code)} />; })}</Group>}</Load>}
      </View>
    </Screen>
  );
}

import { Segmented } from '@/components/ui/Segmented';
import { useLocale } from '@/providers/useLocale';
import { useMarketView } from '../hooks/marketViewStore';

export function ViewSwitch() {
  const { t } = useLocale();
  const { map, set } = useMarketView();
  return <Segmented style={{ marginTop: 14, marginBottom: 12 }} label={t('markets.view')} value={map ? 'map' : 'list'} onChange={(k) => set(k === 'map')} options={[{ key: 'list', title: t('markets.list') }, { key: 'map', title: t('markets.map') }]} />;
}

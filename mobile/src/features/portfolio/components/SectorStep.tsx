import type { SectorRowDto } from '@meezan/core/contracts/market/SectorRowDto';
import { useQuery } from '@tanstack/react-query';
import { Group } from '@/components/ui/Group';
import { Icon } from '@/components/ui/icons/Icon';
import { IconTile } from '@/components/ui/icons/IconTile';
import { ListBones } from '@/components/ui/ListBones';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { keys } from '@/lib/queries/keys';
import { useLocale } from '@/providers/useLocale';
import { portfolioApi } from '../api/portfolioApi';
import { useSectorFlow } from '../hooks/sectorFlowStore';

/** Which sector is next. A sector already done says what stayed from it, and opens again to change it. */
export function SectorStep({ picks, onOpen }: { picks: readonly string[]; onOpen(sector: SectorRowDto): void }) {
  const { t, count } = useLocale();
  const { sectors: done } = useSectorFlow();
  const sectors = useQuery({ queryKey: [...keys.market, 'sectors'], queryFn: ({ signal }) => portfolioApi.sectors(signal) });
  // A share taken out on the simplifier page is not kept any more.
  const keptOf = (s: SectorRowDto) => { const kept = done[s.id]?.kept; return kept && !picks.includes(kept.ticker) ? undefined : kept; };
  const note = (s: SectorRowDto) => { const kept = keptOf(s); return kept ? t('sectors.kept', { name: kept.name }) : kept === null ? t('sectors.skipped') : count('stock', s.stocks); };
  return (
    <Load query={sectors} bones={<ListBones rows={9} />}>
      {(list) => (
        <Group style={{ marginTop: 16 }}>
          {list.filter((s) => s.stocks > 1).sort((a, b) => b.stocks - a.stocks).map((s) => (
            <Row key={s.id} tall testID={`flow-sector-${s.id}`} icon={<IconTile name={s.icon} />} title={s.name} note={note(s)} end={keptOf(s) ? <Icon name="check" size={20} color="positive" /> : undefined} onPress={() => onOpen(s)} />
          ))}
        </Group>
      )}
    </Load>
  );
}

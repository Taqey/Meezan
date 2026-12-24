import type { ShariahState } from '@meezan/core/contracts/market/ShariahState';
import { Group } from '@/components/ui/Group';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Row } from '@/components/ui/Row';
import { useLocale } from '@/providers/useLocale';

/** The verdict in one line; its reasons open in a sheet. */
export function ShariahBtn({ state, text, onPress }: { state: ShariahState; text: string; onPress(): void }) {
  const { t } = useLocale();
  return <Group style={{ marginTop: 12 }}><Row tall testID="shariah" icon={<IconTile kind="shariah" />} title={t('stock.shariah')} note={t('stock.shariahNote')} value={text} valueWeight="semibold" valueColor={state === 'compliant' ? 'positive' : state === 'nonCompliant' ? 'negative' : 'muted'} onPress={onPress} /></Group>;
}

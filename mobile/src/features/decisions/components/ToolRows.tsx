import { router } from 'expo-router';
import { Group } from '@/components/ui/Group';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Row } from '@/components/ui/Row';
import { useLocale } from '@/providers/useLocale';
import type { ToolEntry } from '../hooks/useToolMenu';

export function ToolRows({ tools }: { tools: readonly ToolEntry[] }) {
  const { t } = useLocale();
  return <Group>{tools.map((x) => <Row key={x.key} tall testID={x.testID} icon={<IconTile kind={x.icon} />} title={x.title} note={x.note} disabled={x.soon} value={x.soon ? t('fund.soon') : undefined} onPress={() => router.push(x.href)} />)}</Group>;
}

import { Group } from '@/components/ui/Group';
import { Icon } from '@/components/ui/icons/Icon';
import { Row } from '@/components/ui/Row';
import { useLocale } from '@/providers/useLocale';
import type { Method } from '../hooks/usePurification';

/** The four methods. One without a rate for this stock stays in the list and says so. */
export function MethodList({ items, value, onChoose }: { items: readonly { method: Method; available: boolean }[]; value: Method | null; onChoose(method: Method): void }) {
  const { t } = useLocale();
  return (
    <Group>
      {items.map(({ method, available }) => (
        <Row key={method} tall testID={`method-${method}`} title={t(`purify.${method}`)} note={t(available ? `purify.${method}.note` : 'purify.unavailable')} disabled={!available} state={{ selected: method === value, disabled: !available }} chevron={false} end={method === value ? <Icon name="check" size={22} color="positive" /> : undefined} onPress={() => onChoose(method)} />
      ))}
    </Group>
  );
}

import { View } from 'react-native';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useDates } from '@/lib/dates/useDates';
import { useCategories } from '@/lib/expenses/useCategories';
import { formatNumber } from '@/lib/format/formatNumber';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import type { NotebookRow } from '../hooks/useNotebook';

interface NotebookRowsProps {
  rows: readonly NotebookRow[];
  onKind(row: NotebookRow): void;
  onEdit(row: NotebookRow): void;
  onRemove(row: NotebookRow): void;
}

export function NotebookRows({ rows, onKind, onEdit, onRemove }: NotebookRowsProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const dates = useDates();
  const { byId, parentOf } = useCategories();
  const days = [...new Set(rows.map((x) => x.on))].sort().reverse();
  return days.map((day) => {
    const list = rows.filter((x) => x.on === day);
    return (
      <View key={day} style={{ marginTop: 12 }}>
        <View style={{ flexDirection: 'row', justifyContent: 'space-between', marginHorizontal: 4, marginBottom: 4 }}><Txt size={15} weight="semibold" color="muted">{dates.withWeekday(day)}</Txt><Txt size={15} weight="semibold" color="muted">{formatNumber(list.reduce((sum, x) => sum + x.amount, 0))}</Txt></View>
        {list.map((x) => (
          <View key={x.id} style={{ flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 56, borderRadius: 18, backgroundColor: c.surface, paddingStart: 16, paddingEnd: 6, marginTop: 6 }}>
            <View style={{ flex: 1, paddingVertical: 6 }}>
              <Txt weight="semibold" line={1.35}>{x.text || (x.categoryId === undefined ? '—' : byId(x.categoryId)?.name)}</Txt>
              {x.categoryId === undefined ? <LinkBtn size={15} color="negative" title={t('notebook.pickKind')} onPress={() => onKind(x)} style={{ alignSelf: 'flex-start', marginStart: -6 }} /> : <Txt size={14} color="muted">{parentOf(x.categoryId)?.name}</Txt>}
              {x.unsure ? <Txt size={14} color="negative">{t('notebook.twoNumbers')}</Txt> : null}
            </View>
            <LinkBtn title={formatNumber(x.amount)} onPress={() => onEdit(x)} />
            <Tap onPress={() => onRemove(x)} label={`${t('notebook.removeLine')}: ${x.text}`} style={{ width: 44, height: 44, borderRadius: 22, alignItems: 'center', justifyContent: 'center' }}><Icon name="close" size={20} color="muted" /></Tap>
          </View>
        ))}
      </View>
    );
  });
}

import type { ExpenseDto } from '@meezan/core/contracts/money/ExpenseDto';
import { View } from 'react-native';
import { router } from 'expo-router';
import { useCategories } from '@/lib/expenses/useCategories';
import { useEditedExpense } from '@/lib/expenses/draftExpenseStore';
import { useDates } from '@/lib/dates/useDates';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { Group } from '../ui/Group';
import { Tap } from '../ui/Tap';
import { Txt } from '../ui/Txt';

export type FeedItem = Omit<ExpenseDto, 'id'> & { id?: number };

/** Expenses in a box; tapping one opens it for a change. Those still on the phone say so. */
export function ExpenseFeed({ items, showDay = true }: { items: readonly FeedItem[]; showDay?: boolean }) {
  const { t } = useLocale();
  const { byId } = useCategories();
  const dates = useDates();
  const money = useMoney();
  const edit = useEditedExpense((s) => s.edit);
  return (
    <Group>
      {items.map((x) => {
        const name = x.note || byId(x.categoryId)?.name || '';
        const small = [x.id === undefined ? t('expense.waiting') : '', showDay ? dates.near(x.on) : ''].filter(Boolean).join(' · ');
        return (
          <Tap key={x.clientId} testID="expense-row" onPress={() => { edit(x); router.push('/expense'); }} scale={0.99} label={`${name}، ${small}، ${money(x.amount)}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 52, paddingHorizontal: 18, paddingVertical: 6 }}>
            <View style={{ flex: 1, flexDirection: 'row', flexWrap: 'wrap', alignItems: 'baseline', columnGap: 8 }}>
              <Txt weight="semibold">{name}</Txt>
              {small ? <Txt size={14} color="muted">{small}</Txt> : null}
            </View>
            <Txt weight="semibold">{money(x.amount)}</Txt>
          </Tap>
        );
      })}
    </Group>
  );
}

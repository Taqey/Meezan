import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Txt } from '@/components/ui/Txt';
import { useDueText } from '@/lib/dates/useDueText';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Something to pay this month, with its one button. */
export function DueCard({ item, onPay }: { item: CommitmentDto; onPay(): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const due = useDueText();
  const money = useMoney();
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: 12, backgroundColor: c.surface, borderRadius: 22, paddingHorizontal: 16, paddingVertical: 12, marginTop: 12 }}>
      <View style={{ flex: 1 }}><Txt weight="semibold">{item.name || t(`commitment.${item.type}`)}</Txt><Txt size={15} color="muted">{item.dueDayKnown ? due(item.nextDue) : t('commitments.dueThisMonth')}</Txt></View>
      <Txt weight="semibold">{money(item.amount)}</Txt>
      <Btn testID={`pay-${item.type}`} title={t('commitments.pay')} height={46} size={16} style={{ width: 92 }} onPress={onPay} />
    </View>
  );
}

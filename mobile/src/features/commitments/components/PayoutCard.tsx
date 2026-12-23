import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

export function PayoutCard({ item, onReceive }: { item: CommitmentDto; onReceive(): void }) {
  const { t } = useLocale();
  const money = useMoney();
  return (
    <Card style={{ borderRadius: 26, paddingHorizontal: 20, paddingVertical: 18, marginTop: 14 }}>
      <Txt size={19} weight="display">{t('commitments.payoutTitle')}</Txt>
      <Txt color="muted" style={{ marginTop: 4, marginBottom: 14 }}>{t('commitments.payoutNote', { payout: money(item.gameya?.payout ?? 0), owed: money(item.owedAfterPayout ?? 0) })}</Txt>
      <Btn title={t('commitments.payoutGot')} height={52} onPress={onReceive} />
    </Card>
  );
}

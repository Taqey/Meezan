import { router } from 'expo-router';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import type { MyMoney } from '@/lib/queries/useMyMoney';
import { useLocale } from '@/providers/useLocale';
import { useToolInputs } from '../hooks/toolInputsStore';
import type { Advice } from '../hooks/useBorrowAdvice';

/** Advice under the numbers. The person always decides. */
export function AdviceCard({ advice: { title, lines, goal }, my }: { advice: Advice; my: MyMoney }) {
  const { t } = useLocale();
  const save = useToolInputs((s) => s.save);
  const open = () => { if (!goal) return; save('goal', { t: goal.price, k: goal.months, h: 0, i: Math.round((my.assumptions?.inflation ?? 12) * 2) / 2 }); router.push('/decide/goal'); };
  return (
    <Card style={{ paddingHorizontal: 18, paddingVertical: 16 }}>
      <Txt testID="advice" size={19} weight="display">{title}</Txt>
      {lines.map((x) => <Txt key={x} style={{ marginTop: 6 }}>{x}</Txt>)}
      {goal ? <Btn testID="advice-goal" kind="raised" height={50} title={t('advice.goal')} style={{ marginTop: 14 }} onPress={open} /> : null}
      <Txt size={15} color="muted" style={{ marginTop: 10 }}>{t('advice.yours')}</Txt>
    </Card>
  );
}

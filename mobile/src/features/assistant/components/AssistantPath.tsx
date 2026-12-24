import type { PathItemDto } from '@meezan/core/contracts/assistant/PathItemDto';
import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { SetupLockSheet } from '@/components/money/SetupLockSheet';
import { setupRoute } from '@/lib/money/setupRoute';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { PathStep } from './PathStep';

interface Station {
  title: string;
  note: string;
  percent?: number;
  open(): void;
}

/** Budget, emergency fund, debts, investing: always in this order. */
export function AssistantPath({ path, ready, pending }: { path: readonly PathItemDto[]; ready: boolean; pending: readonly SetupStep[] }) {
  const { t } = useLocale();
  const money = useMoney();
  const [locked, setLocked] = useState(false);
  const lock = () => setLocked(true);
  const station = (x: PathItemDto): Station => {
    const amount = money(x.amount ?? 0);
    switch (x.code) {
      case 'budget': return { title: t('assistant.budget'), note: !ready ? t('assistant.budgetStart') : t(x.state === 'problem' ? 'assistant.budgetShort' : 'assistant.budgetLeft', { amount }), open: () => router.push(ready ? '/budget' : setupRoute(pending)) };
      case 'emergency': return { title: t('assistant.emergency'), note: x.isMonthDone ? t('assistant.monthDone') : ready ? t('assistant.emergencyOf', { saved: amount, target: money(x.target ?? 0) }) : t('assistant.emergencyStart'), percent: ready && x.target && !x.isMonthDone ? ((x.amount ?? 0) / x.target) * 100 : undefined, open: ready ? () => router.push('/emergency') : lock };
      case 'debts': return { title: t('assistant.debts'), note: x.isMonthDone ? t('assistant.monthDone') : !ready ? t('assistant.debtsStart') : x.state === 'done' ? t('assistant.debtsNone') : t(x.hasHighDebt ? 'assistant.debtsHigh' : 'assistant.debtsSet', { amount }), open: ready ? () => router.push('/commitments') : lock };
      case 'invest': return { title: t('assistant.invest'), note: x.band ? t('assistant.investPlan', { band: t(`band.${x.band}`) }) : t(x.started ? 'assistant.investResume' : 'assistant.investStart'), open: () => router.push(x.state === 'done' ? '/invest' : '/invest/questions') };
    }
  };
  return (
    <View>
      {path.map((x, i) => { const { open, ...words } = station(x); return <PathStep key={x.code} {...words} at={i + 1} state={x.state} afterDone={path[i - 1]?.state === 'done'} onPress={open} testID={`path-${x.code}`} />; })}
      <SetupLockSheet open={locked} onClose={() => setLocked(false)} pending={pending} />
    </View>
  );
}

import type { PurchaseBody } from '@meezan/core/contracts/assistant/PurchaseBody';
import { useState } from 'react';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useErrorText } from '@/lib/errors/useErrorText';
import { goBack } from '@/lib/nav/goBack';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { assistantApi } from '../api/assistantApi';
import { usePlan } from '../hooks/useAssistantData';

/** Writes down something the user bought; it joins their savings and is compared with the plan. */
export function PurchaseScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const buckets = usePlan().data?.allocations.map((a) => a.bucket) ?? (['core', 'fi', 'gold'] as const);
  const [busy, setBusy] = useState(false);
  const save = async (a: Answers) => {
    if (busy) return;
    setBusy(true);
    try {
      await assistantApi.purchase({ bucket: a.bucket as PurchaseBody['bucket'], amount: Number(a.amount), on: cairoToday() });
      refresh();
      goBack();
      toast(t('purchase.done'));
    } catch (error) {
      toast(errorText(error));
      setBusy(false);
    }
  };
  return (
    <Wizard
      questions={() => [
        { key: 'bucket', kind: 'choice', title: t('purchase.what'), note: t('purchase.whatNote'), options: [...buckets.map((value) => ({ value, title: t(`bucket.${value}`) })), { value: 'stocks', title: t('purchase.stocks') }] },
        { key: 'amount', kind: 'amount', title: t('purchase.amount'), quick: [1000, 3000, 5000, 10000] },
      ]}
      onDone={(a) => void save(a)} onExit={goBack} phase={busy ? 'busy' : 'idle'}
    />
  );
}

import { useState } from 'react';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useErrorText } from '@/lib/errors/useErrorText';
import { emergencyFund } from '@/lib/money/emergencyFund';
import { goBack } from '@/lib/nav/goBack';
import { useEmergency } from '@/lib/queries/useEmergency';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** What is already in the emergency fund. */
export function EmergencyAmountScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const saved = useEmergency().data?.saved;
  const [busy, setBusy] = useState(false);
  const save = async (amount: number) => {
    if (busy) return;
    setBusy(true);
    try { await emergencyFund.set(amount); refresh(); goBack(); toast(t('common.saved')); } catch (error) { toast(errorText(error)); setBusy(false); }
  };
  return (
    <QuestionScreen
      key={saved === undefined ? 'waiting' : 'ready'} question={{ key: 'amount', kind: 'amount', title: t('emergency.haveTitle'), note: t('emergency.haveNote'), quick: [5000, 10000, 20000, 50000], zeroOk: true }}
      value={saved} submit={t('common.save')} phase={busy ? 'busy' : 'idle'} onBack={goBack} onAnswer={(value) => void save(Number(value))}
    />
  );
}

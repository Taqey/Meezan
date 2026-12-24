import { useState } from 'react';
import { AmountDisplay } from '@/components/ui/AmountDisplay';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { NumberPad } from '@/components/ui/NumberPad';
import { typeDigit } from '@/components/ui/typeDigit';
import { useLocale } from '@/providers/useLocale';

interface CardAmountSheetProps {
  open: boolean;
  amount: number;
  onClose(): void;
  onPay(amount: number): Promise<void>;
}

/** A card is rarely paid with the same amount twice, so it is confirmed first. */
export function CardAmountSheet({ open, amount, onClose, onPay }: CardAmountSheetProps) {
  const { t } = useLocale();
  const [typed, setTyped] = useState({ amount, fresh: true });
  const [busy, setBusy] = useState(false);
  const pay = async () => { if (busy) return; setBusy(true); await onPay(typed.amount); setBusy(false); };
  return (
    <BottomSheet open={open} onClose={onClose} title={t('task.cardTitle')} footer={<Btn testID="card-pay" kind="green" title={typed.amount ? t('task.pay') : t('amount.type')} disabled={!typed.amount} phase={busy ? 'busy' : 'idle'} onPress={() => void pay()} />}>
      <AmountDisplay value={typed.amount} unit={t('common.pounds')} />
      <NumberPad extra="000" onKey={(key) => setTyped((now) => ({ amount: typeDigit(now.amount, key, now.fresh), fresh: false }))} />
    </BottomSheet>
  );
}

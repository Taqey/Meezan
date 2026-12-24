import type { PaymentKind } from '@meezan/core/contracts/money/PaymentKind';
import { create } from 'zustand';
import type { MoneyFrom } from './MoneyFrom';

interface Known {
  source?: PaymentKind | 'notIncome';
  from?: MoneyFrom;
  amount?: number;
}

/** "I got money" opened from somewhere that already knows a part of the answers. */
export const useAddMoney = create<{ known: Known; open(known: Known): void }>((set) => ({ known: {}, open: (known) => set({ known }) }));

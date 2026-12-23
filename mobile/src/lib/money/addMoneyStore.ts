import type { PaymentKind } from '@meezan/core/contracts/money/PaymentKind';
import { create } from 'zustand';

/** "I got money" opened from the salary card already knows the source. */
export const useAddMoney = create<{ source?: PaymentKind; from(source?: PaymentKind): void }>((set) => ({ source: undefined, from: (source) => set({ source }) }));

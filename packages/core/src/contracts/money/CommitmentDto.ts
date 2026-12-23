import type { CommitmentBody } from './CommitmentBody';

export interface CommitmentDto extends CommitmentBody {
  id: number;
  monthlyReserve: number;
  reservedSoFar: number;
  effectiveRate?: number;
  earlyPaymentSaving?: number;
  owedAfterPayout?: number;
  isDueNow: boolean;
  isPaidThisMonth: boolean;
  canReceivePayout: boolean;
}

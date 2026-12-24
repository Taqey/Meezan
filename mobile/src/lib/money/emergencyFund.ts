import type { EmergencyMoveBody } from '@meezan/core/contracts/money/EmergencyMoveBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { api } from '@/lib/apiClient';

/** The emergency fund's own balance. */
export const emergencyFund = {
  /** From the money in hand. */
  transfer: (amount: number) => api.post<MoneyWriteResultDto>('/money/emergency/transfer', { amount }),
  /** Between savings and the fund. */
  move: (body: EmergencyMoveBody) => api.post<MoneyWriteResultDto>('/money/emergency/move', body),
  /** What is already in it. */
  set: (amount: number) => api.put('/money/emergency', { amount }),
};

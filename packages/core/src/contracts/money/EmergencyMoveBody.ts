/** Between savings and the emergency fund. The money in hand does not change. */
export interface EmergencyMoveBody {
  way: 'in' | 'out';
  amount: number;
  /** Omitted on the way out: cash savings. */
  savingsId?: number;
}

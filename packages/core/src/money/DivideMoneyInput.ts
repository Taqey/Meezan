export interface DivideMoneyInput {
  /** Of the running period, with what was carried over. */
  income: number;
  inHand: number;
  reserved: number;
  /** Still to move to the emergency fund. */
  emergencyDue: number;
}

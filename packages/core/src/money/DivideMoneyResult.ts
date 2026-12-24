export interface DivideMoneyResult {
  reserved: number;
  /** Never more than what is there after the commitments. */
  emergency: number;
  left: number;
  toCover: number;
}

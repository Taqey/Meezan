/** Exact number of payments, with a part for the last one. Infinity when the payment does not cover the interest. */
export function paymentsToClear(balance: number, monthlyRate: number, payment: number): number {
  if (payment <= balance * monthlyRate) return Infinity;
  if (monthlyRate === 0) return balance / payment;
  return -Math.log(1 - (monthlyRate * balance) / payment) / Math.log(1 + monthlyRate);
}

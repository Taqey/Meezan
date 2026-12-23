/** The yearly rate, in percent, that makes the monthly payments worth the amount received. */
export function internalYearlyRate(received: number, payment: number, payments: number): number {
  if (!(received > 0) || payment * payments <= received) return 0;
  let low = 0;
  let high = 1;
  for (let i = 0; i < 90; i++) {
    const middle = (low + high) / 2;
    if ((payment * (1 - (1 + middle) ** -payments)) / middle > received) low = middle;
    else high = middle;
  }
  return high * 1200;
}

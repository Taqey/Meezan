export interface ZakatInput {
  cashAndBankEgp: number;
  gold24kGrams: number;
  gold21kGrams: number;
  gold24kPricePerGramEgp: number;
  stocksMarketValueEgp: number;
  fundsValueEgp: number;
  shortTermDebtsEgp: number;
}

export interface ZakatResult {
  nisabThresholdEgp: number;
  zakatableNetWealthEgp: number;
  isZakatDue: boolean;
  zakatDueEgp: number;
}

export function calculateZakat(input: ZakatInput): ZakatResult {
  const price24 = Math.max(0, input.gold24kPricePerGramEgp);
  const nisabThresholdEgp = 85 * price24;
  const gold21Equiv = Math.max(0, input.gold21kGrams) * (21 / 24);
  const goldValue = (Math.max(0, input.gold24kGrams) + gold21Equiv) * price24;

  const gross =
    Math.max(0, input.cashAndBankEgp) +
    goldValue +
    Math.max(0, input.stocksMarketValueEgp) +
    Math.max(0, input.fundsValueEgp);

  const zakatableNetWealthEgp = Math.max(0, gross - Math.max(0, input.shortTermDebtsEgp));
  const isZakatDue = nisabThresholdEgp > 0 && zakatableNetWealthEgp >= nisabThresholdEgp;

  return {
    nisabThresholdEgp,
    zakatableNetWealthEgp,
    isZakatDue,
    zakatDueEgp: isZakatDue ? zakatableNetWealthEgp * 0.025 : 0,
  };
}

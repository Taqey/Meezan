import type { EmergencyTransferInput } from './EmergencyTransferInput';
import type { EmergencyTransferResult } from './EmergencyTransferResult';
import { DEBT_RATES } from '../assistant/DEBT_RATES';
import { emergencyRate } from './emergencyRate';
import { floorTo50 } from './floorTo50';
import { roundMoney } from './roundMoney';
import { roundTo50 } from './roundTo50';

const SAFE_RESERVE = 0.36;
const HEAVY_RESERVE = 0.43;

/** This month's part for the emergency fund: a percentage of what arrived that fits the person and never squeezes the month. */
export function emergencyTransfer(input: EmergencyTransferInput): EmergencyTransferResult {
  const { incomeKinds, income, carriedOver, monthlyReserve, monthlyNeed, target, moved } = input;
  // Measured before this month's transfer, so moving the money never changes its own percentage.
  const before = Math.max(0, input.saved - moved);
  const rate = emergencyRate(incomeKinds, before, target, monthlyNeed);
  if (income <= 0 || rate.percent === 0) return { percent: 0, planned: 0, due: 0, forDebt: 0, facts: [] };

  const facts = [...rate.facts];
  let percent = rate.percent;
  const load = monthlyReserve / Math.max(input.usualIncome, income + carriedOver);
  if (load > HEAVY_RESERVE) { percent /= 4; facts.push('veryHeavyReserve'); }
  else if (load > SAFE_RESERVE) { percent /= 2; facts.push('heavyReserve'); }

  const essentials = input.isEstimate ? Math.max(0, income * 0.5 - monthlyReserve) : input.essentials;
  const ceiling = floorTo50(Math.max(0, income + carriedOver - monthlyReserve - essentials) / 2);
  const wanted = roundTo50((income * percent) / 100);
  const tight = ceiling < wanted || wanted === 0;
  const part = Math.min(wanted, ceiling);

  const costly = input.topDebtRate > DEBT_RATES.high && before >= monthlyNeed;
  if (costly) facts.push('costlyDebt');
  if (tight) facts.push('tight');
  const share = costly ? roundTo50(part / 2) : part;
  const planned = roundMoney(Math.min(share, target - before));
  return {
    percent: tight || planned < share ? Math.round((planned / income) * 100) : costly ? percent / 2 : percent,
    planned,
    due: roundMoney(Math.max(0, planned - moved)),
    forDebt: roundMoney(part - share),
    facts,
  };
}

import type { UsualEssentialsInput } from './UsualEssentialsInput';
import type { UsualEssentialsResult } from './UsualEssentialsResult';
import { roundTo50 } from './roundTo50';
import { roundMoney } from './roundMoney';

const ENOUGH_DAYS = 28;
const ENOUGH_RECORDS = 8;

const FAR = 0.15;

/** What the user said, and it changes only when they say so. Without an answer: what they recorded, and until then half of the income, instalments included. */
export function usualEssentials(input: UsualEssentialsInput): UsualEssentialsResult {
  const { usualIncome, monthlyReserve, recorded, recordedDays, daysWithRecords, told } = input;
  const spent = recordedDays >= ENOUGH_DAYS && daysWithRecords >= ENOUGH_RECORDS ? roundTo50((recorded * 30) / recordedDays) : undefined;
  if (told != null) return { amount: told, isEstimate: false, spent: spent !== undefined && Math.abs(spent - told) > told * FAR ? spent : undefined };
  if (spent !== undefined) return { amount: spent, isEstimate: false };
  return { amount: roundMoney(Math.max(0, usualIncome * 0.5 - monthlyReserve)), isEstimate: true };
}

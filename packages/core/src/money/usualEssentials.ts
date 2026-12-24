import type { UsualEssentialsInput } from './UsualEssentialsInput';
import type { UsualEssentialsResult } from './UsualEssentialsResult';
import { roundTo50 } from './roundTo50';
import { roundMoney } from './roundMoney';

const ENOUGH_DAYS = 28;
const ENOUGH_RECORDS = 8;

/** Essentials are never asked for: they are what the user recorded, and until then the 50 of 50/30/20, instalments included. */
export function usualEssentials(input: UsualEssentialsInput): UsualEssentialsResult {
  const { usualIncome, monthlyReserve, recorded, recordedDays, daysWithRecords, told } = input;
  if (recordedDays >= ENOUGH_DAYS && daysWithRecords >= ENOUGH_RECORDS) return { amount: roundTo50((recorded * 30) / recordedDays), isEstimate: false };
  if (told != null) return { amount: told, isEstimate: false };
  return { amount: roundMoney(Math.max(0, usualIncome * 0.5 - monthlyReserve)), isEstimate: true };
}

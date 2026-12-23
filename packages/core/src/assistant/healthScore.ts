import type { HealthDto } from '../contracts/assistant/HealthDto';
import type { HealthPartDto } from '../contracts/assistant/HealthPartDto';
import type { HealthScoreInput } from './HealthScoreInput';

const SAFE_DEBT = 0.36;
const HEAVY_DEBT = 0.5;
const FULL_SURPLUS = 0.2;

/** Out of 100. lowest is the part furthest from its full mark. */
export function healthScore(input: HealthScoreInput): HealthDto {
  const { saved, target, debtPayments, usualIncome, usualSurplus, extrasSpent, extrasLimit } = input;
  const debt = usualIncome > 0 ? (HEAVY_DEBT - debtPayments / usualIncome) / (HEAVY_DEBT - SAFE_DEBT) : 0;
  const surplus = usualIncome > 0 ? usualSurplus / usualIncome / FULL_SURPLUS : 0;
  const parts = [
    part('emergency', 30, target > 0 ? saved / target : 0),
    part('debt', 25, debt),
    part('surplus', 25, surplus),
    part('plan', 20, keptToPlan(extrasSpent, extrasLimit)),
  ];
  const lowest = parts.reduce((low, item) => (item.score / item.outOf < low.score / low.outOf ? item : low));
  return { score: parts.reduce((sum, { score }) => sum + score, 0), parts, lowest: lowest.code };
}

function part(code: HealthPartDto['code'], outOf: number, ratio: number): HealthPartDto {
  return { code, score: Math.round(outOf * Math.min(1, Math.max(0, ratio))), outOf };
}

function keptToPlan(spent: number, limit: number): number {
  if (spent <= limit) return 1;
  return limit > 0 ? 1 - (spent - limit) / limit : 0;
}

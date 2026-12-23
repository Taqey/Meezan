import type { PathItemDto } from '../contracts/assistant/PathItemDto';
import type { AssistantPathInput } from './AssistantPathInput';
import { DEBT_RATES } from './DEBT_RATES';

/** Budget, emergency fund, debts, investing: always in this order. */
export function assistantPath(input: AssistantPathInput): PathItemDto[] {
  return [budget(input), emergency(input), debts(input), invest(input)];
}

function budget({ setupDone, usualSurplus }: AssistantPathInput): PathItemDto {
  if (!setupDone) return { code: 'budget', state: 'current' };
  return { code: 'budget', state: usualSurplus < 0 ? 'problem' : 'done', amount: Math.abs(usualSurplus) };
}

function emergency({ setupDone, usualSurplus, saved, target }: AssistantPathInput): PathItemDto {
  if (!setupDone) return { code: 'emergency', state: 'waiting' };
  const state = saved >= target ? 'done' : usualSurplus < 0 ? 'waiting' : 'current';
  return { code: 'emergency', state, amount: Math.min(saved, target), target };
}

function debts({ setupDone, commitments, monthlyReserve, topDebtRate }: AssistantPathInput): PathItemDto {
  if (!setupDone) return { code: 'debts', state: 'waiting' };
  if (commitments === 0) return { code: 'debts', state: 'done' };
  return { code: 'debts', state: 'waiting', amount: monthlyReserve, hasHighDebt: topDebtRate > DEBT_RATES.high };
}

function invest({ answered, totalQuestions, band }: AssistantPathInput): PathItemDto {
  return { code: 'invest', state: answered >= totalQuestions ? 'done' : 'waiting', started: answered > 0, band };
}

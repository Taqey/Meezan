import type { GoalSavingInput } from './GoalSavingInput';
import { roundMoney } from '../money/roundMoney';

export function goalSaving({ cost, months, saved, inflation }: GoalSavingInput) {
  const futureCost = cost * (1 + inflation / 100) ** (months / 12);
  return { futureCost: roundMoney(futureCost), monthly: roundMoney(Math.max(0, (futureCost - saved) / Math.max(1, months))) };
}

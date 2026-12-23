import type { Bucket } from '../contracts/assistant/Bucket';
import type { AllocationInput } from './AllocationInput';
import type { PlanRuleCode } from './PlanRuleCode';
import { chooseEquityRule } from './chooseEquityRule';
import { needsMoneySoon } from './needsMoneySoon';

const SMALL_MONTHLY = 3000;
const GOLD = { conservative: 10, balanced: 7.5, growth: 5 } as const;
const CORE_SHARE = { conservative: 0.8, balanced: 0.7, growth: 0.6 } as const;

type Shares = Partial<Record<Bucket, number>>;

/** Percentages by bucket. Core index funds hold the larger part of the stocks. */
export function allocateBuckets({ plan, band, score, monthlyMoney }: AllocationInput): { code: PlanRuleCode; shares: Shares } {
  const { answers, age, lumpSum } = plan;
  const shariahOnly = answers.sh === 'sh';
  const gold = answers.gd === 'yes' ? GOLD[band] : 0;

  if (needsMoneySoon(answers)) {
    const rest = 100 - gold;
    return { code: 'shortHorizon', shares: shariahOnly ? { fi: rest, gold } : { fi: rest * 0.65, capital_preservation: rest * 0.35, gold } };
  }
  if (monthlyMoney < SMALL_MONTHLY && lumpSum < SMALL_MONTHLY * 12) {
    return { code: 'smallAmount', shares: gold > 0 ? { balanced: 60, fi: 30, gold: 10 } : { balanced: 60, fi: 40 } };
  }
  if (age >= 60) {
    return { code: 'age60', shares: shariahOnly ? { fi: 65, balanced: 35 - gold, gold } : { fi: 45, capital_preservation: 30, balanced: 25 - gold, gold } };
  }
  if (age >= 50) {
    return { code: 'age50', shares: shariahOnly ? { fi: 55, balanced: 45 - gold, gold } : { fi: 35, capital_preservation: 25, balanced: 40 - gold, gold } };
  }

  const { code, equity } = chooseEquityRule(band, score, age);
  const core = equity * CORE_SHARE[band];
  const goldPart = Math.min(gold, 100 - equity);
  return { code, shares: { core, sat: equity - core, fi: 100 - equity - goldPart, gold: goldPart } };
}

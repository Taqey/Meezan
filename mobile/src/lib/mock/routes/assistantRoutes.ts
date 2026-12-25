import type { AssumptionsDto } from '@meezan/core/contracts/assistant/AssumptionsDto';
import type { Bucket } from '@meezan/core/contracts/assistant/Bucket';
import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import type { PlanAmountsBody } from '@meezan/core/contracts/assistant/PlanAmountsBody';
import type { PurchaseBody } from '@meezan/core/contracts/assistant/PurchaseBody';
import type { SaveDecisionBody } from '@meezan/core/contracts/market/SaveDecisionBody';
import type { AssessmentAnswers } from '@meezan/core/assistant/AssessmentAnswers';
import { assistantPath } from '@meezan/core/assistant/assistantPath';
import { healthScore } from '@meezan/core/assistant/healthScore';
import { investmentPlan } from '@meezan/core/assistant/investmentPlan';
import { dayParts } from '@/lib/dates/dayParts';
import { commitmentName } from '../commitmentName';
import { picksFor } from '../market';
import type { MockRequest, MockRoutes } from '../MockContext';
import { MockError } from '../MockError';
import type { MockState } from '../MockState';
import { nextStepOf, pendingSteps, picture, QUESTIONS, rateOf, tasksOf, topDebt, usualIncome } from '../money';

const dated = (value: number, on = '2026-12-24') => ({ value, on });
/** The values of backend/tools/sql/tool-rates.sql. */
const toolRates: AssumptionsDto['rates'] = {
  inflation: dated(13.9, '2026-12-23'), safeReturn: dated(20, '2026-12-23'), fixedIncome: dated(21, '2026-12-23'), certificate: dated(18.75), schoolFees: dated(10, '2026-12-20'),
  bill91: dated(25.161, '2026-12-20'), bill182: dated(25.806), bill273: dated(26.331, '2026-12-20'), bill364: dated(26.517), usd: dated(53.85), eur: dated(57.47), sar: dated(14.35), aed: dated(14.66), kwd: dated(173.71),
};

/** Placeholders until the owner sets them in admin. */
export const assumptions: AssumptionsDto = { inflation: 13.9, referenceRate: 20, returns: { core: 30, sat: 30, balanced: 25, fi: 21, capital_preservation: 21, gold: 15 }, rates: toolRates, gold21: 5600, gold24: 6400, goldOn: '2026-12-23', goldSource: 'Masrawy' };

const isShariah = (s: MockState) => s.answers.sh === 'sh';
let last = 50_000;

function planOf(r: MockRequest): InvestmentPlanDto {
  const s = r.state;
  if (Object.keys(s.answers).length < QUESTIONS) throw new MockError(404, { ar: 'لسه ماخلصتش الأسئلة.', en: 'The questions aren’t finished yet.' }, r.lang, 'notAnswered');
  const p = picture(s);
  const debt = topDebt(s);
  const plan = investmentPlan({
    answers: s.answers as unknown as AssessmentAnswers, age: dayParts(p.today).year - s.details.birthYear, stableIncome: s.details.incomeKinds.includes('salary'), soleBreadwinner: s.details.dependants > 0 && s.details.hasSecondIncome === false,
    emergencyCoverage: p.emergency.target ? s.emergency / p.emergency.target : 1, emergencyShare: p.emergency.share, usualSurplus: p.usual.surplus, topDebtRate: debt ? rateOf(debt) : 0, monthly: s.monthly, lumpSum: s.lumpSum, returns: assumptions.returns, inflation: assumptions.inflation,
  });
  const owned = (bucket: string) => s.purchases.filter((x) => x.bucket === bucket).reduce((t, x) => t + x.amount, 0);
  return { ...plan, lumpSum: s.lumpSum, way: s.way, allocations: plan.allocations.map((a) => ({ ...a, top: picksFor(a.bucket, isShariah(s), r.lang)[0], owned: owned(a.bucket) + (a.bucket === 'core' ? owned('stocks') : 0) || undefined })) };
}

export const assistantRoutes: MockRoutes = {
  'GET /assistant': (r) => {
    const s = r.state; const p = picture(s); const answered = Object.keys(s.answers).length; const debt = topDebt(s);
    return {
      step: nextStepOf(s, p, (x) => commitmentName(x, r.lang)), savingsTotal: s.savings.reduce((t, x) => t + x.amount, 0),
      path: assistantPath({ setupDone: pendingSteps(s).length === 0, usualSurplus: p.usual.surplus, saved: s.emergency, target: p.emergency.target, commitments: s.commitments.length, monthlyReserve: p.monthlyReserve, topDebtRate: debt ? rateOf(debt) : 0, commitmentsDone: tasksOf(s, p, () => '').every((x) => x.isDone), emergencyDone: p.toFund > 0 && p.division.emergency === 0, answered, totalQuestions: QUESTIONS, band: answered >= QUESTIONS ? planOf(r).band : undefined }),
    };
  },
  'GET /assistant/emergency': (r) => { const p = picture(r.state); const { share: _, ...e } = p.emergency; const saved = r.state.emergency; return { ...e, saved, suggestedTransfer: p.division.emergency, percent: p.transfer.percent, facts: p.facts, monthsToFinish: p.transfer.planned > 0 && saved < e.target ? Math.ceil((e.target - saved) / p.transfer.planned) : undefined, movedThisMonth: p.toFund > 0, taken: p.fromFund || undefined, refillMonths: p.fromFund && p.transfer.planned ? Math.ceil(p.fromFund / p.transfer.planned) : undefined, isEstimate: p.essentials.isEstimate || undefined }; },
  'GET /assistant/gap': (r) => { const p = picture(r.state); return { shortfall: p.usual.shortfall, essentials: p.essentials.amount, reserved: p.monthlyReserve, usualIncome: usualIncome(r.state) }; },
  'GET /assistant/health': (r) => { const p = picture(r.state); return healthScore({ saved: r.state.emergency, target: p.emergency.target, debtPayments: p.monthlyReserve, usualIncome: usualIncome(r.state), usualSurplus: p.usual.surplus, extrasSpent: p.extrasSpent, extrasLimit: p.limits.extrasLimit }); },
  'GET /assistant/assessment': (r) => ({ answers: r.state.answers, answered: Object.keys(r.state.answers).length, total: QUESTIONS }),
  'PUT /assistant/assessment': (r) => { r.state.answers = { ...r.state.answers, ...(r.body as { answers: MockState['answers'] }).answers }; return { answers: r.state.answers, answered: Object.keys(r.state.answers).length, total: QUESTIONS }; },
  'GET /assistant/plan': planOf,
  'PUT /assistant/plan': (r) => { const b = r.body as PlanAmountsBody; if (b.monthly !== undefined) r.state.monthly = b.monthly; if (b.lumpSum !== undefined) r.state.lumpSum = b.lumpSum; if (b.way) r.state.way = b.way; return planOf(r); },
  'GET /assistant/funds/:bucket': (r) => picksFor(r.params[0] as Bucket, isShariah(r.state), r.lang),
  'POST /assistant/purchases': (r) => { const b = r.body as PurchaseBody; r.state.purchases.push(b); const id = ++last; r.state.savings.push({ id, kind: b.bucket === 'gold' ? 'gold' : 'funds', amount: b.amount, place: b.bucket === 'gold' ? 'goldFund' : b.bucket === 'fi' ? 'moneyMarket' : b.bucket === 'stocks' ? 'stocks' : 'equityFund' }); return { id }; },
  'GET /assistant/decisions': (r) => r.state.decisions,
  'POST /assistant/decisions': (r) => { const saved = { ...(r.body as SaveDecisionBody), id: ++last, savedAt: new Date().toISOString() }; r.state.decisions.unshift(saved); return saved; },
  'DELETE /assistant/decisions/:id': (r) => { r.state.decisions = r.state.decisions.filter((x) => x.id !== Number(r.params[0])); },
  'GET /assumptions': () => assumptions,
};

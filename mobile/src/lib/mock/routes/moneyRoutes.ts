import type { BulkExpensesBody } from '@meezan/core/contracts/money/BulkExpensesBody';
import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import type { CoverBody } from '@meezan/core/contracts/money/CoverBody';
import type { EmergencyMoveBody } from '@meezan/core/contracts/money/EmergencyMoveBody';
import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import type { IncomeSourceDto } from '@meezan/core/contracts/money/IncomeSourceDto';
import type { MoneySetupBody } from '@meezan/core/contracts/money/MoneySetupBody';
import type { MoneySetupDto } from '@meezan/core/contracts/money/MoneySetupDto';
import type { PayCommitmentBody } from '@meezan/core/contracts/money/PayCommitmentBody';
import type { PaymentBody } from '@meezan/core/contracts/money/PaymentBody';
import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import type { TransferBody } from '@meezan/core/contracts/money/TransferBody';
import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import { addMonths } from '@meezan/core/money/dates/addMonths';
import { earlyPaymentSaving } from '@meezan/core/money/earlyPaymentSaving';
import { gameyaStatus } from '@meezan/core/money/gameyaStatus';
import { categories } from '../categories';
import { commitmentName } from '../commitmentName';
import type { MockRequest, MockRoutes } from '../MockContext';
import { MockError } from '../MockError';
import type { MockCommitment, MockState } from '../MockState';
import { homeOf, monthOf, monthsAway, pendingSteps, picture, rateOf, usualIncome, write } from '../money';
import { breakdownOf, statsOf } from '../stats';
import { noticesOf } from './accountRoutes';

let last = 10_000;
const newId = () => ++last;
const tooMuch = (r: MockRequest) => new MockError(422, { ar: 'المبلغ أكبر من اللي متاح هناك.', en: 'The amount is larger than what is there.' }, r.lang);
const missing = (r: MockRequest) => new MockError(404, { ar: 'مش موجود.', en: 'Not found.' }, r.lang, 'notFound');

const setupOf = (s: MockState): MoneySetupDto => {
  const { essentials, usual } = picture(s);
  return { usualIncome: usualIncome(s), essentials: essentials.amount, essentialsEstimated: essentials.isEstimate || undefined, essentialsTold: s.told !== undefined || undefined, essentialsSpent: s.essentialsKept ? undefined : essentials.spent, extrasLimit: usual.extrasLimit, pending: pendingSteps(s) };
};

/** Puts money into cash savings and tells how to take it back out. */
const toCash = (s: MockState, amount: number): number => {
  const cash = s.savings.find((x) => x.kind === 'cash');
  if (cash) { cash.amount += amount; return cash.id; }
  const id = newId();
  s.savings.push({ id, kind: 'cash', amount, place: 'bank' });
  return id;
};
const takeBack = (s: MockState, id: number | undefined, amount: number) => { s.savings = s.savings.map((x) => (x.id === id ? { ...x, amount: x.amount - amount } : x)).filter((x) => x.amount > 0); };

const addExpense = (s: MockState, body: ExpenseBody): number => {
  const known = s.expenses.find((x) => x.clientId === body.clientId);
  if (known) return known.id;
  const id = newId();
  s.expenses.push({ ...body, id });
  return id;
};

function commitmentDto(s: MockState, x: MockCommitment): CommitmentDto {
  const p = picture(s);
  const paid = p.isPaid(x);
  const rate = rateOf(x);
  const g = x.gameya ? gameyaStatus({ today: p.today, amount: x.amount, gameya: x.gameya, paidThisMonth: paid }) : undefined;
  const { paid: _, payoutReceived, ...body } = x;
  const left = g ? g.left : x.paymentsLeft;
  const saving = rate && x.paymentsLeft ? earlyPaymentSaving({ amount: x.amount, everyMonths: x.everyMonths, paymentsLeft: x.paymentsLeft, yearlyRate: rate }) : 0;
  return {
    ...body, paymentsLeft: left, monthlyReserve: p.reserveOf(x), effectiveRate: rate ? Math.round(rate * 10) / 10 : undefined, earlyPaymentSaving: saving > 1 ? saving : undefined, owedAfterPayout: g?.owedAfterPayout,
    isDueNow: !paid && left !== 0 && monthsAway(p.today, x.nextDue) <= 0, isPaidThisMonth: paid, canReceivePayout: !!x.gameya && !payoutReceived && monthsAway(x.gameya.payoutMonth, p.today) === 0,
  };
}

const fromBody = (body: CommitmentBody, id: number, today: string): MockCommitment => {
  const { paidThisMonth, ...rest } = body;
  const made: MockCommitment = { ...rest, id, reservedSoFar: body.alreadyReserved };
  if (body.gameya) made.nextDue = paidThisMonth ? addMonths(body.nextDue, 1) : body.nextDue;
  if (paidThisMonth) made.paid = { on: today, amount: body.amount, reserve: body.amount, before: { nextDue: body.nextDue, reservedSoFar: 0 } };
  return made;
};

const find = (r: MockRequest): MockCommitment => { const x = r.state.commitments.find((c) => c.id === Number(r.params[0])); if (!x) throw missing(r); return x; };

export const moneyRoutes: MockRoutes = {
  'GET /home': (r) => homeOf(r.state, (x) => commitmentName(x, r.lang), noticesOf(r.state, r.lang).length > 0),
  'GET /money/setup': (r) => setupOf(r.state),
  'PUT /money/setup': (r) => {
    const s = r.state; const b = r.body as MoneySetupBody;
    const kind = s.details.incomeKinds[0] ?? 'salary';
    if (b.usualIncome !== undefined) { const main = s.income[0]; if (main) main.usualAmount = b.usualIncome; else s.income.push({ kind, usualAmount: b.usualIncome }); }
    if (b.essentials !== undefined) { s.told = b.essentials; s.essentialsKept = undefined; } else if (b.keepEssentials) s.essentialsKept = true;
    return setupOf(s);
  },
  'GET /money/income-sources': (r) => r.state.income,
  'PUT /money/income-sources': (r) => { r.state.income = r.body as IncomeSourceDto[]; return r.state.income; },
  'POST /money/payments': (r) => {
    const s = r.state; const b = r.body as PaymentBody;
    const known = s.payments.find((p) => p.clientId === b.clientId);
    if (known) return { id: known.id, inHand: picture(s).inHand };
    return write(s, () => {
      const id = newId();
      const starts = b.kind === 'salary' || b.kind === 'job' || b.kind === 'ownerDraw';
      const left = starts ? monthOf(s).left : 0;
      const payment: MockState['payments'][number] = { ...b, id };
      if (starts && left > 0) { if (b.leftover === 'savings') payment.leftoverSavingsId = toCash(s, left); payment.carriedOver = b.leftover === 'savings' ? 0 : left; }
      if (b.destination === 'savings') payment.leftoverSavingsId = toCash(s, b.amount);
      s.payments.push(payment);
      if (b.kind === 'salary') { const main = s.income.find((x) => x.kind === 'salary'); if (main) main.usualAmount = b.amount; else s.income.push({ kind: 'salary', usualAmount: b.amount }); }
      return id;
    });
  },
  'DELETE /money/payments/:id': (r) => write(r.state, () => { const p = r.state.payments.pop(); if (p?.destination === 'savings') takeBack(r.state, p.leftoverSavingsId, p.amount); return undefined; }),
  'GET /money/categories': (r) => categories(r.lang),
  'GET /money/expenses': (r) => {
    const { query } = r; const page = Number(query.get('page') ?? 1); const pageSize = Number(query.get('pageSize') ?? 30); const category = Number(query.get('categoryId') ?? 0);
    const [from, to] = [query.get('from') ?? '', query.get('to') ?? '9999'];
    const list = r.state.expenses.filter((x) => x.on >= from && x.on <= to && (!category || x.categoryId === category)).sort((a, b) => b.on.localeCompare(a.on) || b.id - a.id);
    return { items: list.slice((page - 1) * pageSize, page * pageSize), page, pageSize, totalItems: list.length };
  },
  'POST /money/expenses': (r) => write(r.state, () => addExpense(r.state, r.body as ExpenseBody)),
  'POST /money/expenses/bulk': (r) => write(r.state, () => { (r.body as BulkExpensesBody).expenses.forEach((x) => addExpense(r.state, x)); return undefined; }),
  'PUT /money/expenses/:id': (r) => write(r.state, () => { const id = Number(r.params[0]); r.state.expenses = r.state.expenses.map((x) => (x.id === id ? { ...x, ...(r.body as ExpenseBody), id } : x)); return id; }),
  'DELETE /money/expenses/:id': (r) => write(r.state, () => { r.state.expenses = r.state.expenses.filter((x) => x.id !== Number(r.params[0])); return undefined; }),
  'GET /money/expenses/usual': (r) => {
    const seen = new Map<number, { count: number; total: number }>();
    [...r.state.expenses].sort((a, b) => a.on.localeCompare(b.on) || a.id - b.id).forEach((x) => seen.set(x.categoryId, { count: (seen.get(x.categoryId)?.count ?? 0) + 1, total: (seen.get(x.categoryId)?.total ?? 0) + x.amount }));
    return [...seen].sort((a, b) => b[1].count - a[1].count).slice(0, 5).map(([categoryId, { count, total }]) => ({ categoryId, averageAmount: total / count < 100 ? Math.round(total / count) : Math.round(total / count / 5) * 5 }));
  },
  'GET /money/stats': (r) => statsOf(r.state, (r.query.get('unit') ?? 'month') as StatsUnit),
  'GET /money/stats/breakdown': (r) => breakdownOf(r.state, (r.query.get('unit') ?? 'month') as StatsUnit, r.query.get('key') ?? '', r.query.has('parentId') ? Number(r.query.get('parentId')) : undefined),
  'GET /money/month': (r) => monthOf(r.state),
  'POST /money/month/close': (r) => write(r.state, () => { const m = monthOf(r.state); const id = newId(); r.state.movements.push({ id, on: picture(r.state).today, way: 'moved', amount: m.left, savingsId: toCash(r.state, m.left) }); r.state.closedPeriod = m.period.start; return id; }),
  'GET /money/commitments': (r) => { const p = picture(r.state); const room = usualIncome(r.state) - p.essentials.amount - p.monthlyReserve; return { monthlyReserve: p.monthlyReserve, reservedNow: p.reserved, shortBy: room < 0 && pendingSteps(r.state).length === 0 ? -room : undefined, items: r.state.commitments.map((x) => commitmentDto(r.state, x)).sort((a, b) => a.nextDue.localeCompare(b.nextDue)) }; },
  'POST /money/commitments': (r) => { const id = newId(); r.state.commitments.push(fromBody(r.body as CommitmentBody, id, picture(r.state).today)); return { id }; },
  'PUT /money/commitments/:id': (r) => { const old = find(r); const next = { ...fromBody(r.body as CommitmentBody, old.id, picture(r.state).today) }; r.state.commitments = r.state.commitments.map((x) => (x.id === old.id ? { ...next, paid: next.paid ?? (x.gameya ? undefined : x.paid) } : x)); return { id: old.id }; },
  'DELETE /money/commitments/:id': (r) => { const old = find(r); r.state.commitments = r.state.commitments.filter((x) => x !== old); },
  'POST /money/commitments/:id/payment': (r) => { const x = find(r); return write(r.state, () => {
    const p = picture(r.state);
    const amount = (r.body as PayCommitmentBody | undefined)?.amount ?? x.amount;
    x.paid = { on: p.today, amount, reserve: x.type === 'creditCard' ? amount : p.reserveOf(x), before: { nextDue: x.nextDue, paymentsLeft: x.paymentsLeft, reservedSoFar: x.reservedSoFar } };
    if (x.paymentsLeft) x.paymentsLeft--;
    x.reservedSoFar = 0;
    if (x.everyMonths) x.nextDue = addMonths(x.nextDue, x.everyMonths); else x.paymentsLeft = 0;
    return x.id;
  }); },
  'DELETE /money/commitments/:id/payment': (r) => { const x = find(r); return write(r.state, () => { if (x.paid) Object.assign(x, x.paid.before); x.paid = undefined; return x.id; }); },
  'POST /money/commitments/:id/set-aside': (r) => { const x = find(r); return write(r.state, () => { x.setAside = picture(r.state).today; return x.id; }); },
  'DELETE /money/commitments/:id/set-aside': (r) => { const x = find(r); return write(r.state, () => { x.setAside = undefined; return x.id; }); },
  'POST /money/commitments/:id/payout': (r) => { const x = find(r); return write(r.state, () => { x.payoutReceived = true; if (x.gameya) toCash(r.state, x.gameya.payout); return x.id; }); },
  'GET /money/savings': (r) => r.state.savings,
  'POST /money/savings': (r) => { const id = newId(); r.state.savings.push({ ...(r.body as SavingsBody), id }); return { id }; },
  'PUT /money/savings/:id': (r) => { const id = Number(r.params[0]); r.state.savings = r.state.savings.map((x) => (x.id === id ? { ...(r.body as SavingsBody), id } : x)); return { id }; },
  'DELETE /money/savings/:id': (r) => { r.state.savings = r.state.savings.filter((x) => x.id !== Number(r.params[0])); },
  'PUT /money/emergency': (r) => { r.state.emergency = (r.body as TransferBody).amount; },
  'POST /money/emergency/transfer': (r) => write(r.state, () => { const { amount } = r.body as TransferBody; const id = newId(); r.state.emergency += amount; r.state.movements.push({ id, on: picture(r.state).today, way: 'moved', amount, emergency: amount }); return id; }),
  'POST /money/emergency/move': (r) => write(r.state, () => {
    const s = r.state; const { way, amount, savingsId } = r.body as EmergencyMoveBody; const id = newId();
    const into = way === 'in' ? amount : -amount;
    if (s.emergency + into < 0) throw tooMuch(r);
    s.emergency += into;
    const account = savingsId ?? toCash(s, 0);
    s.savings = s.savings.map((x) => (x.id === account ? { ...x, amount: x.amount - into } : x));
    s.movements.push({ id, on: picture(s).today, way: 'shift', amount, emergency: into, savingsId: account });
    return id;
  }),
  'DELETE /money/movements/:id': (r) => write(r.state, () => {
    const s = r.state; const m = s.movements.find((x) => x.id === Number(r.params[0]));
    if (!m) return undefined;
    s.movements = s.movements.filter((x) => x !== m);
    s.emergency -= m.emergency ?? 0;
    if (m.way === 'shift') { s.savings = s.savings.map((x) => (x.id === m.savingsId ? { ...x, amount: x.amount + (m.emergency ?? 0) } : x)); return undefined; }
    if (m.emergency) return undefined;
    if (m.way === 'moved') { takeBack(s, m.savingsId, m.amount); s.closedPeriod = undefined; }
    else if (m.borrowed) s.commitments = s.commitments.filter((x) => x.id !== m.commitmentId);
    else if (m.savingsId) s.savings = s.savings.map((x) => (x.id === m.savingsId ? { ...x, amount: x.amount + m.amount } : x));
    else s.commitments = s.commitments.map((x) => (x.id === m.commitmentId ? { ...x, reservedSoFar: x.reservedSoFar + m.amount } : x));
    return undefined;
  }),
  'POST /money/cover': (r) => write(r.state, () => {
    const s = r.state; const b = r.body as CoverBody; const today = picture(s).today; const id = newId();
    const base = { id, on: today, way: 'taken' as const, amount: b.amount };
    if (b.from === 'emergency') { if (s.emergency < b.amount) throw tooMuch(r); s.emergency -= b.amount; s.movements.push({ ...base, emergency: -b.amount }); }
    else if (b.from === 'savings') { s.savings = s.savings.map((x) => (x.id === b.sourceId ? { ...x, amount: x.amount - b.amount } : x)); s.movements.push({ ...base, savingsId: b.sourceId }); }
    else if (b.from === 'reserve') { s.commitments = s.commitments.map((x) => (x.id === b.sourceId ? { ...x, reservedSoFar: x.reservedSoFar - b.amount } : x)); s.movements.push({ ...base, commitmentId: b.sourceId }); }
    else { const debt = newId(); s.commitments.push({ ...(b.debt ?? { type: 'borrowed', amount: b.amount, everyMonths: 0, nextDue: addMonths(today, 1), dueDayKnown: false, paymentsLeft: 1, alreadyReserved: 0 }), id: debt, reservedSoFar: 0, startsAfter: today }); s.movements.push({ ...base, commitmentId: debt, borrowed: true }); }
    return id;
  }),
};

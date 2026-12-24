import type { Day } from '@meezan/core/contracts/common/Day';
import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import { addDays } from '@meezan/core/money/dates/addDays';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { monthDay } from '@/lib/dates/monthDay';
import { monthIndex } from '@/lib/dates/monthIndex';
import { categoryId } from './categories';
import type { MockCommitment, MockState } from './MockState';

export type ScenarioName = 'fresh' | 'new' | 'firstDay' | 'year' | 'over' | 'gap' | 'payday' | 'freelance' | 'investor' | 'beginner' | 'moved';

/** A normal month by item, and how the months of the year differ. Numbers from the approved prototype. */
const MONTH: Record<string, number> = { rent: 7000, cleaning: 350, supermarket: 2600, produce: 950, meat: 1300, bread: 220, coffee: 700, 'eating-out': 1100, delivery: 950, fuel: 1500, taxi: 420, public: 120, cafe: 650, cinema: 250, club: 400, electricity: 450, water: 90, gas: 110, internet: 400, phone: 300, medicine: 250 };
const SEASON = [0.94, 0.9, 1.12, 1.06, 0.97, 1.02, 1.08, 1.1, 1.04, 0.95, 1.05, 0.86];
const EXTRA: Record<string, number>[] = [{}, { clothing: 900 }, { clothing: 2600, gifts: 1500 }, { occasions: 1200 }, { doctor: 600 }, { electricity: 500 }, { travel: 5200, electricity: 700 }, { travel: 1800, electricity: 650 }, { school: 4800, books: 700 }, { 'car-care': 1400 }, { clothing: 1300, gifts: 600 }, {}];

const SAVED: SavingsBody[] = [{ kind: 'cash', amount: 20000, place: 'bank' }, { kind: 'gold', amount: 35000, place: 'bars' }, { kind: 'certificate', amount: 60000, place: 'later' }];

export const INVESTOR = { g: 'grw', n: 'no', h: 7, s1: 10, s2: 5, s3: 10, s4: 10, s5: 10, s6: 5, s7: 10, gd: 'yes', sh: 'sh', tm: 'self' };
const BEGINNER = { g: 'flt', n: 'no', h: 4, s1: 5, s2: 5, s3: 0, s4: 5, s5: 5, s6: 5, s7: 5, gd: 'yes', sh: 'all', tm: 'off' };

export function emptyState(): MockState {
  return {
    email: 'mona@example.com', password: 'mock-pass-1', verified: true, twoFactor: false,
    details: { firstName: 'منى', lastName: 'أحمد', birthYear: dayParts(cairoToday()).year - 29, gender: 'female', incomeKinds: ['salary'], dependants: 2, hasSecondIncome: true },
    settings: { lang: 'ar', theme: 'system', hideAmounts: false, notifyDueDates: true, notifyOverspend: true, notifyPayday: true },
    setupDay: cairoToday(), income: [], noCommitments: false, savingsDone: false,
    payments: [], expenses: [], commitments: [], savings: [], movements: [],
    answers: {}, lumpSum: 0, way: 'funds', purchases: [], decisions: [], favourites: [], alerts: [], picks: [],
  };
}

export function scenario(name: ScenarioName): MockState {
  const s = emptyState();
  const today = cairoToday();
  if (name === 'moved') return { ...s, needsDetails: true };
  if (name === 'fresh' || name === 'new') return s;
  const ready = (income: number, essentials: number) => Object.assign(s, { income: [{ kind: 'salary', usualAmount: income, fromDay: 1, toDay: 3 }], essentials, savingsDone: true });
  const paidOn = (on: Day, amount: number, kind: 'salary' | 'job' = 'salary') => { s.setupDay = monthDay(monthIndex(today) - 11); s.payments.push({ id: 1, clientId: 'seed-pay', kind, amount, on, destination: 'keep', carriedOver: 0 }); };
  const start = monthDay(monthIndex(today));
  const save = (list: SavingsBody[]) => { s.savings = list.map((x, i) => ({ ...x, id: i + 1 })); };
  ready(40000, 16000);
  if (name === 'firstDay') { s.noCommitments = true; s.setupDay = today; return s; }
  if (name === 'gap') {
    ready(18000, 14000); paidOn(start, 18000); save([]);
    s.commitments = [commitment({ id: 1, type: 'car', amount: 6000, everyMonths: 1, nextDue: monthDay(monthIndex(today) + 1, 28), dueDayKnown: true, paymentsLeft: 18, yearlyRate: 26 })];
    return s;
  }
  s.commitments = usualCommitments(today);
  if (name === 'freelance') { paidOn(addDays(today, -12), 40000, 'job'); s.income = [{ kind: 'freelance', usualAmount: 40000 }]; s.details.incomeKinds = ['freelance']; save(SAVED); return s; }
  if (name === 'payday') { const p = dayParts(today); paidOn(monthDay(monthIndex(today) - 1, p.day), 40000); s.income = [{ kind: 'salary', usualAmount: 40000, fromDay: p.day, toDay: Math.min(30, p.day + 3) }]; save(SAVED); return s; }
  paidOn(start, 40000);
  save(SAVED);
  if (name === 'over') { s.expenses = [expense(1, 'gifts', 6400, addDays(today, -1)), expense(2, 'eating-out', 1200, today)]; return s; }
  if (name === 'investor') { s.income = [{ kind: 'salary', usualAmount: 42000, fromDay: 1, toDay: 3 }]; s.payments = s.payments.map((p) => ({ ...p, amount: 42000 })); s.commitments = s.commitments.filter((x) => x.type === 'gameya' || x.type === 'school'); s.answers = INVESTOR; s.picks = ['ABUK', 'SWDY', 'ETEL', 'EFID']; save([{ kind: 'cash', amount: 130000, place: 'bank' }]); return s; }
  if (name === 'beginner') { s.answers = BEGINNER; return s; }
  s.expenses = yearOfExpenses(today);
  return s;
}

const commitment = (x: Omit<MockCommitment, 'alreadyReserved' | 'reservedSoFar'>): MockCommitment => ({ alreadyReserved: 0, reservedSoFar: 0, ...x });
const expense = (id: number, slug: string, amount: number, on: Day) => ({ id, clientId: `seed-${id}`, amount, categoryId: categoryId(slug), on });

function usualCommitments(today: Day): MockCommitment[] {
  const now = monthIndex(today);
  return [
    commitment({ id: 1, type: 'gameya', amount: 2000, everyMonths: 1, nextDue: monthDay(now + 1, 5), dueDayKnown: true, gameya: { startMonth: monthDay(now - 3), payout: 24000, payoutMonth: monthDay(now + 3) }, paid: { on: monthDay(now), reserve: 2000, before: { nextDue: monthDay(now, 5), reservedSoFar: 0 } } }),
    commitment({ id: 2, type: 'mobile', amount: 1500, everyMonths: 1, nextDue: monthDay(now + 1, 1), dueDayKnown: true, paymentsLeft: 8, cashPrice: 15000, paymentsTotal: 12 }),
    commitment({ id: 3, type: 'school', amount: 15000, everyMonths: 12, nextDue: monthDay(now + 6, 15), dueDayKnown: true, paymentsLeft: 3 }),
    commitment({ id: 4, type: 'car', amount: 3000, everyMonths: 1, nextDue: monthDay(now + 1, 3), dueDayKnown: true, paymentsLeft: 18, yearlyRate: 26 }),
  ];
}

function yearOfExpenses(today: Day) {
  const now = monthIndex(today);
  const list: ReturnType<typeof expense>[] = [];
  let id = 0;
  const round10 = (x: number) => Math.round(x / 10) * 10;
  for (let back = 11; back >= 0; back--) {
    const month = now - back;
    const m = ((month % 12) + 12) % 12;
    Object.entries(MONTH).forEach(([slug, base], i) => {
      const amount = slug === 'rent' ? base : round10(base * (SEASON[11 - back] ?? 1) * (1 + (((i * 7 + m * 5) % 9) - 4) / 40));
      const on = monthDay(month, slug === 'rent' ? 1 : 1 + ((i * 5 + m) % (back === 0 ? Math.max(1, dayParts(today).day - 2) : 28)));
      if (on <= today) list.push(expense(++id, slug, amount, on));
    });
    Object.entries(EXTRA[11 - back] ?? {}).forEach(([slug, amount], i) => { const on = monthDay(month, 9 + i * 6); if (on <= today) list.push(expense(++id, slug, amount, on)); });
  }
  list.push(expense(++id, 'supermarket', 350, addDays(today, -1)), expense(++id, 'eating-out', 180, addDays(today, -1)), expense(++id, 'coffee', 85, today));
  return list;
}

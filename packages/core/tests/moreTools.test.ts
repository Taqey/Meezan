import { describe, expect, it } from 'vitest';
import { addDays } from '../src/money/dates/addDays';
import { daysBetween } from '../src/money/dates/daysBetween';
import { nextSeason } from '../src/money/dates/nextSeason';
import { toDate } from '../src/money/dates/toDate';
import { abroadOrStay } from '../src/tools/abroadOrStay';
import { businessOrInvest } from '../src/tools/businessOrInvest';
import { carMonthlyCost } from '../src/tools/carMonthlyCost';
import { creditCardMinimum } from '../src/tools/creditCardMinimum';
import { educationCost } from '../src/tools/educationCost';
import { finishOrSell } from '../src/tools/finishOrSell';
import { foreignIncome } from '../src/tools/foreignIncome';
import { freelanceRunway } from '../src/tools/freelanceRunway';
import { goldOrCertificate } from '../src/tools/goldOrCertificate';
import { loanOrBreak } from '../src/tools/loanOrBreak';
import { netSalary } from '../src/tools/netSalary';
import { salaryTax } from '../src/tools/salaryTax';
import { seasonalPlan } from '../src/tools/seasonalPlan';
import { treasuryBill } from '../src/tools/treasuryBill';
import { weddingBudget } from '../src/tools/weddingBudget';

describe('debts', () => {
  it('shows that a fixed payment ends a card sooner and cheaper than the minimum', () => {
    const r = creditCardMinimum({ balance: 20000, monthlyRate: 3, minimumPercent: 5, minimumAmount: 200 });
    expect(r.firstPayment).toBe(1030);
    expect(r.fixedMonths!).toBeLessThan(r.months!);
    expect(r.fixedInterest!).toBeLessThan(r.interest!);
  });

  it('follows a card without interest to the last pound', () => {
    expect(creditCardMinimum({ balance: 1000, monthlyRate: 0, minimumPercent: 10, minimumAmount: 100 })).toEqual({ firstPayment: 100, months: 10, interest: 0, fixedMonths: 10, fixedInterest: 0 });
  });

  it('pays the last few pounds with the last payment', () => {
    // 200 at 10% a month, half of it or 100: 220 − 110 = 110; 121 − 100 = 21; 23.10 − 23.10 = 0.
    expect(creditCardMinimum({ balance: 200, monthlyRate: 10, minimumPercent: 50, minimumAmount: 100 })).toEqual({ firstPayment: 110, months: 3, interest: 33.1, fixedMonths: 3, fixedInterest: 32.1 });
    // Each month leaves 97.85% of the card. 20,000 falls under one pound after ln(20,000) ÷ −ln(0.9785) = 456 months, not never.
    expect(creditCardMinimum({ balance: 20000, monthlyRate: 3, minimumPercent: 5, minimumAmount: 0 }).months).toBe(456);
    expect(creditCardMinimum({ balance: 20000, monthlyRate: 3, minimumPercent: 5, minimumAmount: 100 }).months).toBe(137);
  });

  it('says when a minimum never clears the card', () => {
    expect(creditCardMinimum({ balance: 20000, monthlyRate: 5, minimumPercent: 5, minimumAmount: 0 }).months).toBeNull();
  });

  it('compares borrowing with breaking a certificate', () => {
    // 48,000 needs 50,000 of a certificate that gives back 96 for each 100: 2,000 lost and 9,000 of return, against 9,600 of interest.
    const input = { need: 48000, certificate: 100000, refund: 96000, certificateRate: 18, loanRate: 20, months: 12 };
    expect(loanOrBreak(input)).toEqual({ broken: 50000, loanCost: 9600, breakCost: 11000, difference: -1400 });
    expect(loanOrBreak({ ...input, need: 97000 })).toBeNull();
  });
});

describe('buying and working', () => {
  it('names the rise that makes finishing a flat better than selling it', () => {
    // One year: 1,200,000 × 1.2 − 60,000 = 1,380,000, less than the 1,400,000 it is worth finished.
    expect(finishOrSell({ priceNow: 1000000, finishingCost: 200000, priceFinished: 1400000, monthlyRent: 5000, returnPercent: 20, years: 1 })).toEqual({ sellEnd: 1440000, rentsEnd: 60000, growthNeeded: -1.43 });
    // Two years: 1,000,000 × 1.44 = 1,440,000. Rents 120,000 × 1.2 + 120,000 = 264,000. 1,176,000 ÷ 1,000,000 = 1.0844².
    expect(finishOrSell({ priceNow: 800000, finishingCost: 200000, priceFinished: 1000000, monthlyRent: 10000, returnPercent: 20, years: 2 })).toEqual({ sellEnd: 1440000, rentsEnd: 264000, growthNeeded: 8.44 });
    expect(finishOrSell({ priceNow: 100000, finishingCost: 0, priceFinished: 100000, monthlyRent: 20000, returnPercent: 20, years: 1 }).growthNeeded).toBeNull();
  });

  it('counts what a car takes in cash', () => {
    expect(carMonthlyCost({ fuel: 2000, upkeep: 1000, yearlyFees: 12000 })).toEqual({ feesMonthly: 1000, monthly: 4000, yearly: 48000 });
  });

  it('names the sales a business needs, with the owner as a cost', () => {
    // 40 of every 100 stay. (15,000 + 10,000) ÷ 0.4 = 62,500, and with the 5,000 the capital would earn, 75,000.
    expect(businessOrInvest({ capital: 300000, buyPrice: 60, sellPrice: 100, fixedCosts: 15000, ownWage: 10000, returnPercent: 20 })).toEqual({ invested: 5000, salesToCover: 62500, salesToWin: 75000 });
    expect(businessOrInvest({ capital: 300000, buyPrice: 100, sellPrice: 100, fixedCosts: 0, ownWage: 0, returnPercent: 20 })).toEqual({ invested: 5000, salesToCover: null, salesToWin: null });
  });

  it('measures how long a freelancer can wait', () => {
    expect(freelanceRunway({ savings: 60000, monthlySpending: 15000, lowIncome: 5000 })).toEqual({ gap: 10000, months: 6, monthsWithoutIncome: 4 });
    expect(freelanceRunway({ savings: 60000, monthlySpending: 15000, lowIncome: 20000 }).months).toBeNull();
  });

  it('compares working abroad with staying, and counts what the family here keeps spending', () => {
    const input = { salaryAbroad: 1500, livingAbroad: 900, exchangeRate: 50, homeWhileAway: 0, oneTimeCosts: 100000, months: 24, salaryHome: 20000, livingHome: 15000 };
    expect(abroadOrStay(input)).toEqual({ monthlyAbroad: 30000, monthlyHome: 5000, abroadEnd: 620000, homeEnd: 120000, difference: 500000, monthsToRecover: 4 });
    // 10,000 a month for 24 months is 240,000 less.
    expect(abroadOrStay({ ...input, homeWhileAway: 10000 })).toEqual({ monthlyAbroad: 20000, monthlyHome: 5000, abroadEnd: 380000, homeEnd: 120000, difference: 260000, monthsToRecover: 7 });
  });
});

describe('saving', () => {
  it('names the growth gold needs after what is lost between buying and selling', () => {
    // 1 year: 1.2 ÷ (4,850 ÷ 5,000 = 0.97) = 1.2371. 2 years: 1.44 ÷ 0.9 = 1.6 = 1.2649².
    expect(goldOrCertificate({ amount: 100000, years: 1, certificateRate: 20, buyPrice: 5000, sellPrice: 4850 })).toEqual({ certificateEnd: 120000, goldToday: 97000, lostPercent: 3, growthNeeded: 23.71 });
    expect(goldOrCertificate({ amount: 100000, years: 2, certificateRate: 20, buyPrice: 5000, sellPrice: 4500 })).toEqual({ certificateEnd: 144000, goldToday: 90000, lostPercent: 10, growthNeeded: 26.49 });
    expect(goldOrCertificate({ amount: 100000, years: 2, certificateRate: 20, buyPrice: 0, sellPrice: 0 }).growthNeeded).toBeNull();
  });

  it('names the rise that makes keeping foreign currency worth it', () => {
    // 1.2 ÷ 1.04 = 1.1538 in a year.
    expect(foreignIncome({ amount: 1000, rateToday: 50, months: 12, poundReturn: 20, foreignReturn: 4 })).toEqual({ today: 50000, changeEnd: 60000, keepEnd: 52000, riseNeeded: 15.38 });
  });

  it('spreads a wedding over its months', () => {
    expect(weddingBudget({ costs: [50000, 150000, 100000], saved: 60000, months: 12 })).toEqual({ total: 300000, left: 240000, monthly: 20000, biggest: 1 });
    expect(weddingBudget({ costs: [0, 0], saved: 5, months: 12 })).toEqual({ total: 0, left: 0, monthly: 0, biggest: null });
  });

  it('has every school year ready in time', () => {
    expect(educationCost({ yearlyFees: 12000, growthPercent: 0, yearsUntil: 1, yearsOfStudy: 2 })).toEqual({ total: 24000, first: 12000, last: 12000, dueNow: 0, monthly: 1000 });
    expect(educationCost({ yearlyFees: 12000, growthPercent: 0, yearsUntil: 0, yearsOfStudy: 2 })).toMatchObject({ dueNow: 12000, monthly: 1000 });
    expect(educationCost({ yearlyFees: 10000, growthPercent: 10, yearsUntil: 1, yearsOfStudy: 1 }).total).toBe(11000);
  });

  it('puts money aside for each season and drops when one passes', () => {
    expect(seasonalPlan({ seasons: [{ amount: 6000, months: 2 }, { amount: 12000, months: 6 }, { amount: 0, months: 1 }] })).toEqual({ total: 18000, monthly: 5000, nearest: 2, monthlyAfter: 2000 });
    expect(seasonalPlan({ seasons: [] })).toEqual({ total: 0, monthly: 0, nearest: null, monthlyAfter: 0 });
  });

  it('takes a fifth of what a treasury bill earns', () => {
    expect(treasuryBill({ amount: 100000, yieldPercent: 25, days: 365 })).toEqual({ net: 20000, gain: 25000, tax: 5000, face: 125000, netYield: 20, discountRate: 20 });
  });
});

describe('salary', () => {
  // Worked by hand from the table of law 7 of 2024.
  it.each([[60000, 0], [75000, 1500], [90000, 3750], [220000, 29750], [420000, 74750], [620000, 124750]])('taxes %i a year', (yearly, tax) => expect(salaryTax(yearly)).toBe(tax));

  it.each([
    ['above 600,000 the free band is lost', 620010, 5500 + 2250 + 26000 + 45000 + 50000],
    ['above 700,000 the 10% band too', 720010, 10500 + 26000 + 45000 + 75000],
    ['above 800,000 the 15% band too', 820010, 40000 + 45000 + 100000],
    ['above 900,000 the 20% band too', 920010, 90000 + 125000],
    ['above 1,200,000 one band and a higher rate', 1320000, 300000 + 27500],
  ])('%s', (_, yearly, tax) => expect(Math.abs(salaryTax(yearly) - tax)).toBeLessThan(3));

  it('uses the insurance of the year', () => {
    expect(netSalary({ gross: 20000, on: '2026-12-24' })).toMatchObject({ insurance: 1837, fund: 10, year: 2026 });
    expect(netSalary({ gross: 20000, on: '2027-01-01' })).toMatchObject({ insurance: 2219.5, year: 2027 });
  });

  it('takes insurance first, then the exemption, then the bands', () => {
    // 10,000 − 1,150 = 8,850; × 12 − 20,000 = 86,200; 1,500 + 2,250 + 3,240 = 6,990 a year. The fund takes 5 in 10,000 of 10,000.
    expect(netSalary({ gross: 10000, on: '2027-03-01' })).toEqual({ net: 8262.5, insurance: 1150, tax: 582.5, fund: 5, year: 2027 });
  });

  it('never gives less for a raise in the usual range', () => {
    let before = 0;
    for (let gross = 3500; gross <= 45000; gross += 500) {
      const { net } = netSalary({ gross, on: '2027-01-01' });
      expect(net).toBeGreaterThan(before);
      before = net;
    }
  });
});

describe('seasons', () => {
  const at = (today: string) => (['ramadan', 'eid', 'school', 'summer'] as const).map((x) => nextSeason(x, today));

  it('finds the next one from the calendars', () => {
    expect(at('2026-12-24')).toEqual(['2027-02-08', '2027-03-09', '2027-09-12', '2027-07-01']);
    expect(at('2027-02-08')).toEqual(['2028-01-28', '2027-03-09', '2027-09-12', '2027-07-01']);
    expect(at('2027-03-09')[1]).toBe('2027-05-16');
    expect(at('2027-07-01').slice(2)).toEqual(['2027-09-12', '2028-07-01']);
  });

  it('stays within two days of the Umm al-Qura calendar', () => {
    const hijri = new Intl.DateTimeFormat('en-u-ca-islamic-umalqura', { month: 'numeric', day: 'numeric', timeZone: 'UTC' });
    const isRamadan = (day: string) => { const [month, date] = hijri.format(toDate(day)).split('/').map(Number); return month === 9 && date === 1; };
    for (let day = '2027-01-01'; day < '2045-01-01'; day = addDays(day, 1)) {
      if (!isRamadan(day)) continue;
      expect(Math.abs(daysBetween(day, nextSeason('ramadan', addDays(day, -30))))).toBeLessThanOrEqual(2);
    }
  });
});

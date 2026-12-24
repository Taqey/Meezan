import { describe, expect, it } from 'vitest';
import { abroadOrStay } from '../src/tools/abroadOrStay';
import { businessOrInvest } from '../src/tools/businessOrInvest';
import { carForWork } from '../src/tools/carForWork';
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

  it('says when a minimum never clears the card', () => {
    expect(creditCardMinimum({ balance: 20000, monthlyRate: 5, minimumPercent: 5, minimumAmount: 0 }).months).toBeNull();
  });

  it('compares borrowing with breaking a certificate', () => {
    expect(loanOrBreak({ need: 100000, certificateRate: 18, loanRate: 20, months: 12, penaltyPercent: 4 })).toEqual({ loanCost: 20000, breakCost: 22000, difference: -2000 });
  });
});

describe('buying and working', () => {
  it('finishes a flat or sells it as it is', () => {
    expect(finishOrSell({ priceNow: 1000000, finishingCost: 200000, priceFinished: 1400000, monthlyRent: 5000, growthPercent: 10, returnPercent: 20, years: 1 })).toEqual({ finishEnd: 1600000, sellEnd: 1440000, difference: 160000, rents: 60000 });
  });

  it('counts the value a car loses', () => {
    expect(carMonthlyCost({ price: 600000, depreciationPercent: 10, fuel: 2000, upkeep: 1000, yearlyFees: 12000 })).toEqual({ running: 4000, lostValue: 5000, monthly: 9000, yearly: 108000 });
  });

  it('takes every cost of a working car, then what its price would earn', () => {
    expect(carForWork({ price: 600000, monthlyTake: 30000, commissionPercent: 20, fuel: 8000, upkeep: 2000, yearlyFees: 12000, depreciationPercent: 10, returnPercent: 20 })).toEqual({ commission: 6000, cost: 16000, net: 8000, invested: 10000, forYourWork: -2000 });
  });

  it('counts the owner as a cost of the business', () => {
    expect(businessOrInvest({ capital: 300000, monthlySales: 100000, goodsPercent: 60, fixedCosts: 15000, ownWage: 10000, returnPercent: 20 })).toEqual({ profit: 15000, invested: 5000, difference: 10000, monthsToRecover: 20, salesNeeded: 62500 });
    expect(businessOrInvest({ capital: 300000, monthlySales: 10000, goodsPercent: 100, fixedCosts: 0, ownWage: 0, returnPercent: 20 })).toMatchObject({ monthsToRecover: null, salesNeeded: null });
  });

  it('measures how long a freelancer can wait', () => {
    expect(freelanceRunway({ savings: 60000, monthlySpending: 15000, lowIncome: 5000 })).toEqual({ gap: 10000, months: 6, monthsWithoutIncome: 4 });
    expect(freelanceRunway({ savings: 60000, monthlySpending: 15000, lowIncome: 20000 }).months).toBeNull();
  });

  it('compares working abroad with staying', () => {
    expect(abroadOrStay({ salaryAbroad: 1500, livingAbroad: 900, exchangeRate: 50, oneTimeCosts: 100000, months: 24, salaryHome: 20000, livingHome: 15000 })).toEqual({ monthlyAbroad: 30000, monthlyHome: 5000, abroadEnd: 620000, homeEnd: 120000, difference: 500000, monthsToRecover: 4 });
  });
});

describe('saving', () => {
  it('takes workmanship and resale from gold, and names the growth that makes both equal', () => {
    const input = { amount: 103000, years: 1, certificateRate: 20, goldGrowth: 20, workmanshipPercent: 3, resalePercent: 2 };
    const r = goldOrCertificate(input);
    expect(r).toMatchObject({ certificateEnd: 123600, goldEnd: 117600, difference: -6000 });
    expect(Math.abs(goldOrCertificate({ ...input, goldGrowth: r.growthNeeded }).difference)).toBeLessThan(10);
  });

  it('names the rise that makes keeping foreign currency worth it', () => {
    const input = { amount: 1000, rateToday: 50, months: 12, currencyRisePercent: 10, poundReturn: 20, foreignReturn: 4 };
    const r = foreignIncome(input);
    expect(r).toMatchObject({ today: 50000, keepEnd: 57200, changeEnd: 60000, difference: -2800 });
    expect(Math.abs(foreignIncome({ ...input, currencyRisePercent: r.riseNeeded }).difference)).toBeLessThan(5);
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
    expect(netSalary({ gross: 20000, on: '2026-12-24' })).toMatchObject({ insurance: 1837, year: 2026 });
    expect(netSalary({ gross: 20000, on: '2027-01-01' })).toMatchObject({ insurance: 2219.5, year: 2027 });
  });

  it('takes insurance first, then the exemption, then the bands', () => {
    // 10,000 − 1,150 = 8,850; × 12 − 20,000 = 86,200; 1,500 + 2,250 + 3,240 = 6,990 a year.
    expect(netSalary({ gross: 10000, on: '2027-03-01' })).toEqual({ net: 8267.5, insurance: 1150, tax: 582.5, year: 2027 });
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

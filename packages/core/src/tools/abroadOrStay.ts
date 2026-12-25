import { roundMoney } from '../money/roundMoney';

interface Input { salaryAbroad: number; livingAbroad: number; exchangeRate: number; homeWhileAway: number; oneTimeCosts: number; months: number; salaryHome: number; livingHome: number }

/** What is left at the end of both ways, in pounds. Abroad is typed in its own currency. homeWhileAway is what the family here keeps spending. */
export function abroadOrStay({ salaryAbroad, livingAbroad, exchangeRate, homeWhileAway, oneTimeCosts, months, salaryHome, livingHome }: Input) {
  const monthlyAbroad = (salaryAbroad - livingAbroad) * exchangeRate - homeWhileAway;
  const monthlyHome = salaryHome - livingHome;
  const more = monthlyAbroad - monthlyHome;
  const abroadEnd = monthlyAbroad * months - oneTimeCosts;
  const homeEnd = monthlyHome * months;
  return {
    monthlyAbroad: roundMoney(monthlyAbroad), monthlyHome: roundMoney(monthlyHome), abroadEnd: roundMoney(abroadEnd), homeEnd: roundMoney(homeEnd), difference: roundMoney(abroadEnd - homeEnd),
    monthsToRecover: more > 0 ? Math.ceil(oneTimeCosts / more) : null,
  };
}

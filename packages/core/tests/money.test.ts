import cases from '../src/money/cases.json';
import { amountOwed } from '../src/money/amountOwed';
import { commitmentReserve } from '../src/money/commitmentReserve';
import { earlyPaymentSaving } from '../src/money/earlyPaymentSaving';
import { effectiveYearlyRate } from '../src/money/effectiveYearlyRate';
import { divideMoney } from '../src/money/divideMoney';
import { emergencyTransfer } from '../src/money/emergencyTransfer';
import { emergencyFund } from '../src/money/emergencyFund';
import { gameyaStatus } from '../src/money/gameyaStatus';
import { limitWarning } from '../src/money/limitWarning';
import { moneyInHand } from '../src/money/moneyInHand';
import { nextStep } from '../src/money/nextStep';
import { periodIncome } from '../src/money/periodIncome';
import { resolvePeriod } from '../src/money/resolvePeriod';
import { savedForEmergency } from '../src/money/savedForEmergency';
import { statsAverage } from '../src/money/statsAverage';
import { threeLimits } from '../src/money/threeLimits';
import { usualEssentials } from '../src/money/usualEssentials';
import { usualMonth } from '../src/money/usualMonth';
import { runCases } from './support/runCases';

runCases(cases, {
  resolvePeriod,
  periodIncome,
  commitmentReserve,
  gameyaStatus,
  effectiveYearlyRate,
  earlyPaymentSaving,
  amountOwed,
  moneyInHand,
  threeLimits,
  limitWarning,
  usualMonth,
  emergencyFund,
  emergencyTransfer,
  divideMoney,
  savedForEmergency,
  nextStep,
  statsAverage,
  usualEssentials,
});

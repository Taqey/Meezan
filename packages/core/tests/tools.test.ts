import cases from '../src/tools/cases.json';
import { breakCertificate } from '../src/tools/breakCertificate';
import { canAfford } from '../src/tools/canAfford';
import { cashOrInstallment } from '../src/tools/cashOrInstallment';
import { debtPayoff } from '../src/tools/debtPayoff';
import { financialIndependence } from '../src/tools/financialIndependence';
import { gameyaOrSave } from '../src/tools/gameyaOrSave';
import { goalSaving } from '../src/tools/goalSaving';
import { inflationErosion } from '../src/tools/inflationErosion';
import { optimizePortfolio } from '../src/tools/optimizePortfolio';
import { purification } from '../src/tools/purification';
import { rankStocks } from '../src/tools/rankStocks';
import { rentOrBuy } from '../src/tools/rentOrBuy';
import { trueLoanRate } from '../src/tools/trueLoanRate';
import { zakat } from '../src/tools/zakat';
import { runCases } from './support/runCases';

runCases(cases, {
  cashOrInstallment,
  trueLoanRate,
  canAfford,
  debtPayoff,
  breakCertificate,
  rentOrBuy,
  goalSaving,
  gameyaOrSave,
  inflationErosion,
  zakat,
  financialIndependence,
  purification,
  optimizePortfolio,
  rankStocks,
});

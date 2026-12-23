export interface CanAffordResult {
  verdict: 'needsIncome' | 'fromExtras' | 'fromSavings' | 'later' | 'tooFar' | 'no';
  workDays?: number;
  incomePercent?: number;
  leftAfter?: number;
  months?: number;
}

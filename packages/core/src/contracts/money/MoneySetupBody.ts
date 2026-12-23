/** Only the answered part is sent. */
export interface MoneySetupBody {
  usualIncome?: number;
  payday?: { fromDay: number; toDay: number };
  salaryArrived?: boolean;
  essentials?: number;
  noCommitments?: boolean;
  savingsDone?: boolean;
}

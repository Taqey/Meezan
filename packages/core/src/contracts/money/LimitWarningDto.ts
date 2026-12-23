export interface LimitWarningDto {
  code: 'extrasOverLimit' | 'essentialsOver80';
  over: number;
  savingsExpected: number;
  savingsTarget: number;
}

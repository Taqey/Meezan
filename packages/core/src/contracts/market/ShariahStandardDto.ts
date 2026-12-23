export interface ShariahStandardDto {
  key: string;
  result: 'pass' | 'fail' | 'noData';
  maxIncome?: number;
  maxDebt?: number;
}

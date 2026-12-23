export interface AllocationSlice {
  key: 'money_market' | 'core_equity' | 'growth_sectors' | 'gold' | 'balanced';
  labelAr: string;
  labelEn: string;
  percent: number;
  monthlyEgp: number;
}

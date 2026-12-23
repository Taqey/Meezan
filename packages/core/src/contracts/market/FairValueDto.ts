import type { FairMethod } from './FairMethod';

export interface FairValueDto {
  method: FairMethod;
  value: number;
  gapPct: number;
  growthPct?: number;
}

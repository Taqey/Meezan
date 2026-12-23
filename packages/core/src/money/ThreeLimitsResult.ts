import type { ThreeLimitsDto } from '../contracts/money/ThreeLimitsDto';

export interface ThreeLimitsResult extends ThreeLimitsDto {
  essentialsNeed: number;
}

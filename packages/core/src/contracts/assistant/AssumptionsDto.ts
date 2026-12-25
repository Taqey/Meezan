import type { Bucket } from './Bucket';
import type { RateDto } from './RateDto';
import type { RateKey } from './RateKey';
import type { Day } from '../common/Day';

export interface AssumptionsDto {
  inflation: number;
  referenceRate: number;
  returns: Record<Bucket, number>;
  /** Left out when the admin has not set it. */
  rates: Partial<Record<RateKey, RateDto>>;
  gold21?: number;
  gold24?: number;
  goldOn?: Day;
  goldSource?: string;
}

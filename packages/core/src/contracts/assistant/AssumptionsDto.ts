import type { Bucket } from './Bucket';
import type { Day } from '../common/Day';

export interface AssumptionsDto {
  inflation: number;
  referenceRate: number;
  returns: Record<Bucket, number>;
  gold21?: number;
  gold24?: number;
  goldOn?: Day;
  goldSource?: string;
}

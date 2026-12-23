import type { Bucket } from './Bucket';
import type { Day } from '../common/Day';

export interface PurchaseBody {
  bucket: Bucket | 'stocks';
  amount: number;
  on: Day;
}

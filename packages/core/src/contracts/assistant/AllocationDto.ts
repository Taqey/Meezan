import type { Bucket } from './Bucket';
import type { FundPickDto } from './FundPickDto';

export interface AllocationDto {
  bucket: Bucket;
  percent: number;
  top?: FundPickDto;
  owned?: number;
}

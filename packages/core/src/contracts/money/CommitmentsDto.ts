import type { CommitmentDto } from './CommitmentDto';

export interface CommitmentsDto {
  monthlyReserve: number;
  reservedNow: number;
  shortBy?: number;
  items: CommitmentDto[];
}

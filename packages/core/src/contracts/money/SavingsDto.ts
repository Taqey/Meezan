import type { SavingsBody } from './SavingsBody';

export interface SavingsDto extends SavingsBody {
  id: number;
  countsForEmergency: boolean;
}

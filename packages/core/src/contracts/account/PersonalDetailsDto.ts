import type { Gender } from './Gender';
import type { IncomeKind } from './IncomeKind';

export interface PersonalDetailsDto {
  firstName: string;
  lastName: string;
  birthYear: number;
  gender: Gender;
  incomeKinds: IncomeKind[];
  dependants: number;
  hasSecondIncome: boolean | null;
}

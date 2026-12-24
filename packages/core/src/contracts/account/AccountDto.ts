import type { PersonalDetailsDto } from './PersonalDetailsDto';

export interface AccountDto {
  email: string;
  twoFactorEnabled: boolean;
  /** Missing exactly when `needsDetails` is true. */
  details?: PersonalDetailsDto;
  needsDetails?: true;
}

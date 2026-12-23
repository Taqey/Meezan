import type { PersonalDetailsDto } from './PersonalDetailsDto';

export interface AccountDto {
  email: string;
  twoFactorEnabled: boolean;
  details: PersonalDetailsDto;
}

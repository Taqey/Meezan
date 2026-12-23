import type { Lang } from '../common/Lang';
import type { PersonalDetailsDto } from './PersonalDetailsDto';

export interface RegisterBody extends PersonalDetailsDto {
  email: string;
  password: string;
  lang: Lang;
  acceptedTermsVersion: number;
  acceptedPrivacyVersion: number;
}

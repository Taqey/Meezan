import type { PersonalDetailsDto } from './PersonalDetailsDto';

/** The two versions are needed only while `needsDetails` is true, and must be the current ones. */
export interface UpdateAccountBody extends PersonalDetailsDto {
  acceptedTermsVersion?: number;
  acceptedPrivacyVersion?: number;
}

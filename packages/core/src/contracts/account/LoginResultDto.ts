import type { SessionDto } from './SessionDto';

/** Either a session or a second step is present, never both. */
export interface LoginResultDto {
  session?: SessionDto;
  challengeToken?: string;
  emailUnverified?: boolean;
}

import type { Instant } from '../common/Instant';

export interface SessionDto {
  accessToken: string;
  refreshToken: string;
  expiresAt: Instant;
  /** The account came from the old site: complete `PUT /me` before anything personal opens. */
  needsDetails?: true;
}

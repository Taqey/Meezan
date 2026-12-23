import type { Instant } from '../common/Instant';

export interface SessionDto {
  accessToken: string;
  refreshToken: string;
  expiresAt: Instant;
}

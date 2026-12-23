import type { AuthUser } from './AuthUser';

export interface AuthSession {
  accessToken: string;
  refreshToken: string;
  user: AuthUser;
}

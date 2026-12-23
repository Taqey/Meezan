import type { AuthSession } from './AuthSession';

export interface TokenStorage {
  getSession(): AuthSession | null;
  setSession(session: AuthSession | null): void;
}

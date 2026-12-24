import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';

/** The user id inside the access token. It is only read here to keep people's data apart, never trusted as proof. */
export function userIdOf(session: SessionDto | null): string | null {
  const part = session?.accessToken.split('.')[1];
  if (!part) return null;
  try {
    const { sub } = JSON.parse(atob(part.replace(/-/g, '+').replace(/_/g, '/'))) as { sub?: unknown };
    return typeof sub === 'string' && sub ? sub : null;
  } catch {
    return null;
  }
}

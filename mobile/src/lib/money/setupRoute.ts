import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';

const ROUTES = { income: '/setup/income', payday: '/setup/payday', essentials: '/setup/essentials', commitments: '/setup/commitments', savings: '/savings/new' } as const;

/** Where the next unanswered money question lives. */
export function setupRoute(pending: readonly SetupStep[]) {
  const next = pending[0];
  return next ? ROUTES[next] : '/home';
}

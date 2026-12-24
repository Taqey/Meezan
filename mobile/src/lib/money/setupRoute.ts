import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';

/** Where the unanswered money question lives. */
export const setupRoute = (pending: readonly SetupStep[]) => (pending.length ? '/setup/income' : '/home');

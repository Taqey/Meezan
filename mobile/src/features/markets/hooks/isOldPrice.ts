import type { Day } from '@meezan/core/contracts/common/Day';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';

const FRESH_DAYS = 7;

/** An old price is shown with its date, and its last change is not presented as today's. */
export const isOldPrice = (on: Day | undefined, today: Day): boolean => on !== undefined && daysBetween(on, today) > FRESH_DAYS;

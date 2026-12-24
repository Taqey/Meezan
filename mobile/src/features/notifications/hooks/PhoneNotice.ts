import type { Day } from '@meezan/core/contracts/common/Day';

/** One reminder this phone will show. */
export interface PhoneNotice {
  id: string;
  on: Day;
  title: string;
  body: string;
}

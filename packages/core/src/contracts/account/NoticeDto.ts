import type { Day } from '../common/Day';

/** The client writes the sentence from the code and its values. */
export interface NoticeDto {
  code: 'dueSoon' | 'extrasNearLimit' | 'paydayNear' | 'paydayDue' | 'monthEnding' | 'alert';
  name?: string;
  amount?: number;
  days?: number;
  on?: Day;
  link: 'commitments' | 'home' | 'month' | 'market';
}

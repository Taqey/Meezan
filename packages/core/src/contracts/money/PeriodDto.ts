import type { Day } from '../common/Day';

export interface PeriodDto {
  start: Day;
  expectedEnd?: Day;
  daysLeft?: number;
  startedBy: 'calendar' | 'payment';
  isFirst: boolean;
  paydayWindow: boolean;
}

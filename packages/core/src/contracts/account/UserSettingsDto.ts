import type { Lang } from '../common/Lang';

export interface UserSettingsDto {
  lang: Lang;
  theme: 'light' | 'dark' | 'system';
  hideAmounts: boolean;
  notifyDueDates: boolean;
  notifyOverspend: boolean;
  notifyPayday: boolean;
}

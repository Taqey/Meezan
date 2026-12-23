import { use } from 'react';
import { LocaleContext } from './LocaleProvider';

export function useLocale() {
  return use(LocaleContext);
}

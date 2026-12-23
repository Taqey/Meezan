import { ar } from '@/lib/i18n/ar';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';

/** Known places are translated; anything else is shown as it was written. */
export function usePlaceName(): (place: string | undefined) => string {
  const { t } = useLocale();
  return (place) => {
    const key = `savings.place.${place}`;
    return place === undefined ? '' : key in ar ? t(key as TextKey) : place;
  };
}

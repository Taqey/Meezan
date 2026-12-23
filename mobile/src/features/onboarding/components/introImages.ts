import type { Lang } from '@meezan/core/contracts/common/Lang';
import type { ImageSourcePropType } from 'react-native';

/** Screenshots of the app itself, taken with sample data. */
export const introImages: Record<Lang, Record<'light' | 'dark', readonly ImageSourcePropType[]>> = {
  ar: {
    light: [require('../../../../assets/intro/ar-light-1.webp'), require('../../../../assets/intro/ar-light-2.webp'), require('../../../../assets/intro/ar-light-3.webp')],
    dark: [require('../../../../assets/intro/ar-dark-1.webp'), require('../../../../assets/intro/ar-dark-2.webp'), require('../../../../assets/intro/ar-dark-3.webp')],
  },
  en: {
    light: [require('../../../../assets/intro/en-light-1.webp'), require('../../../../assets/intro/en-light-2.webp'), require('../../../../assets/intro/en-light-3.webp')],
    dark: [require('../../../../assets/intro/en-dark-1.webp'), require('../../../../assets/intro/en-dark-2.webp'), require('../../../../assets/intro/en-dark-3.webp')],
  },
};

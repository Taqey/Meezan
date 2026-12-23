import type { Lang } from '@meezan/core/contracts/common/Lang';
import { ar } from '@/lib/i18n/ar';
import { en } from '@/lib/i18n/en';
import type { TextKey } from '@/lib/i18n/types';
import type { MockCommitment } from './MockState';

export const commitmentName = (x: Pick<MockCommitment, 'name' | 'type'>, lang: Lang): string => x.name || (lang === 'ar' ? ar : en)[`commitment.${x.type}` as TextKey];

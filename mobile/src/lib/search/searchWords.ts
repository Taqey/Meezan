import { plainText } from '@/lib/expenses/plainText';

/** Letters written in more than one way become one, and "the" is dropped: الزكاة finds زكاة. */
export const searchWords = (text: string): string[] => plainText(text).replace(/(^|\s)ال(?=\S{2})/g, '$1').split(/\s+/).filter(Boolean);

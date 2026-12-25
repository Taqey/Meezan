import type { RateKey } from '@meezan/core/contracts/assistant/RateKey';
import type { Answers } from '@/components/wizard/Wizard';

/** In the order they are offered. The number of an answer is its place here plus one; the one after the last is any other currency. */
export const currencies = ['usd', 'sar', 'aed', 'kwd', 'eur'] as const satisfies readonly RateKey[];

/** Null before it is picked, undefined for a currency we keep no price of. */
export const currencyOf = ({ u }: Answers): RateKey | undefined | null => (u ? currencies[Number(u) - 1] : null);

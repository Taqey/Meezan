const WEEKS = 52;

/** From a rate a person reads, compounded over a year, to the weekly one × 52 the portfolio models work in. */
export const toModelRate = (yearly: number): number => ((1 + yearly) ** (1 / WEEKS) - 1) * WEEKS;

export const fromModelRate = (simple: number): number => (1 + simple / WEEKS) ** WEEKS - 1;

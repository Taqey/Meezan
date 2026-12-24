import { cairoToday } from '@/lib/dates/cairoToday';

const year = () => Number(cairoToday().slice(0, 4));

/** The server keeps the birth year, so the age never goes stale. */
export const ageOf = (birthYear: number): number => year() - birthYear;
export const birthYearOf = (age: number): number => year() - age;

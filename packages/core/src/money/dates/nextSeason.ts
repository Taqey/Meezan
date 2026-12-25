import type { Day } from '../../contracts/common/Day';
import { addDays } from './addDays';
import { daysBetween } from './daysBetween';

export type Season = 'ramadan' | 'eid' | 'school' | 'summer';

/** Twelve Hijri months. A year counted this way stays within two days of the Umm al-Qura calendar until 2045. */
const HIJRI_YEAR = 354.367;
/** The first of Ramadan and both Eids of 1448, by the Umm al-Qura calendar. Egypt goes by sighting the moon, so the day itself can differ by one. */
const RAMADAN = ['2027-02-08'];
const EIDS = ['2027-03-09', '2027-05-16'];
/** The school year began on 12 September 2026 and ends on 24 June 2027. The dates of later years are announced each spring or summer. */
const SCHOOL = '09-12';
const SUMMER = '07-01';

/** The first day of the season that comes after today. */
export function nextSeason(season: Season, today: Day): Day {
  if (season === 'ramadan') return earliest(RAMADAN.map((day) => nextHijri(day, today)));
  if (season === 'eid') return earliest(EIDS.map((day) => nextHijri(day, today)));
  const day = `${today.slice(0, 4)}-${season === 'school' ? SCHOOL : SUMMER}`;
  return day > today ? day : `${Number(today.slice(0, 4)) + 1}${day.slice(4)}`;
}

const earliest = (days: Day[]): Day => [...days].sort()[0]!;

function nextHijri(known: Day, today: Day): Day {
  let years = Math.floor(daysBetween(known, today) / HIJRI_YEAR);
  let day = addDays(known, Math.round(years * HIJRI_YEAR));
  while (day <= today) day = addDays(known, Math.round(++years * HIJRI_YEAR));
  return day;
}

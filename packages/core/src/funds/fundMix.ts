import type { FundLimitDto } from '../contracts/market/FundLimitDto';
import type { FundPart, FundSpread } from './FundSpread';

const sum = (values: readonly number[]) => values.reduce((a, b) => a + b, 0);
const tenth = (v: number) => Math.round(v * 10) / 10;
/** A least share with no largest one, such as "cash is never under 5%". */
const isFloor = (x: FundLimitDto) => x.min > 0 && x.max === 100;

/** Moves the targets inside their limits until they make 100. */
function fit(limits: readonly FundLimitDto[], targets: readonly number[]): number[] {
  const shares = targets.map((t, i) => Math.max(limits[i]!.min, Math.min(limits[i]!.max, t)));
  let left = tenth(100 - sum(shares));
  const room = (i: number) => (left > 0 ? limits[i]!.max - shares[i]! : shares[i]! - limits[i]!.min);
  for (const i of limits.map((_, i) => i).sort((a, b) => room(b) - room(a))) {
    if (Math.abs(left) < 0.1) break;
    const move = Math.sign(left) * Math.min(Math.abs(left), Math.max(0, room(i)));
    shares[i] = tenth(shares[i]! + move);
    left = tenth(left - move);
  }
  // Whole numbers that still make 100: the largest fractions are the ones rounded up.
  const whole = shares.map(Math.floor);
  const order = shares.map((_, i) => i).sort((x, y) => (shares[y]! % 1) - (shares[x]! % 1));
  for (let k = 0, short = 100 - sum(whole); k < short; k++) whole[order[k % order.length]!]!++;
  return whole;
}

/** Kinds that share one leftover are drawn as one part: the prospectus does not say how it is split. */
function parts(limits: readonly FundLimitDto[], shares: readonly number[], together: readonly number[]): FundPart[] {
  const joined = sum(together.map((i) => shares[i]!));
  const join = together.length > 1 && joined > 0;
  return limits.flatMap((limit, i) => {
    if (!join || !together.includes(i)) return [{ limits: [limit], at: i, percent: shares[i]! }];
    return i === together[0] ? [{ limits: together.map((k) => limits[k]!), at: i, percent: joined }] : [];
  });
}

/**
 * How a fund is spread on a usual day and when the market is rough, worked out from the limits of its prospectus.
 * It is what the limits allow, not what the fund holds today. Null when they cannot make a whole.
 */
export function fundMix(limits: readonly FundLimitDto[]): FundSpread | null {
  if (!limits.length || sum(limits.map((x) => x.max)) < 100 || sum(limits.map((x) => x.min)) > 100) return null;
  const all = limits.map((_, i) => i);

  // Usual: the main kind takes all it may, the others share what is left.
  const main = Math.max(0, limits.findIndex((x) => !x.isDefensive));
  const others = sum(limits.filter((_, i) => i !== main).map((x) => x.min));
  const lead = Math.min(limits[main]!.max, Math.max(limits[main]!.min, 100 - others));
  const spare = Math.max(0, 100 - lead - others);
  const sharing = all.filter((i) => i !== main && !(limits[i]!.isDefensive && isFloor(limits[i]!)));
  const most = sum(sharing.map((i) => limits[i]!.max));
  const usualShares = fit(limits, limits.map((x, i) => (i === main ? lead : !sharing.includes(i) || !most ? x.min : x.min + Math.min(x.max - x.min, (x.max / most) * spare))));
  const usual = parts(limits, usualShares, spare > 0 && most > spare ? sharing : []);

  // Rough: growth falls to its least, cash and debt take the rest.
  const safe = all.filter((i) => limits[i]!.isDefensive && !isFloor(limits[i]!));
  const floors = all.filter((i) => limits[i]!.isDefensive && isFloor(limits[i]!));
  const budget = Math.max(0, 100 - sum(limits.filter((x) => !x.isDefensive || isFloor(x)).map((x) => x.min)));
  const wanted = sum(safe.map((i) => limits[i]!.max));
  const extra = Math.max(0, budget - wanted);
  const roomy = sum(floors.map((i) => 100 - limits[i]!.min));
  const roughShares = fit(limits, limits.map((x, i) => (safe.includes(i) ? (wanted <= budget ? x.max : (x.max / wanted) * budget) : floors.includes(i) && roomy ? x.min + ((100 - x.min) / roomy) * extra : x.min)));
  const rough = parts(limits, roughShares, budget > 0 && wanted > budget ? safe : []);

  const same = usual.length === rough.length && usual.every((x, i) => x.percent === rough[i]!.percent && x.limits.length === rough[i]!.limits.length);
  return { usual, rough: same ? null : rough };
}

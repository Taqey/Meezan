import { formatNumber } from './formatNumber';

/** "12.5%", with a plus sign when asked for. */
export function formatPercent(value: number, options: { sign?: boolean; digits?: number } = {}): string {
  return `${options.sign && value > 0 ? '+' : ''}${formatNumber(value, options.digits ?? 2)}%`;
}

import type { FavouriteDividendDto } from '@meezan/core/contracts/account/FavouriteDividendDto';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import { fireEvent, render, screen } from '@testing-library/react-native';
import { groupMarks } from '@/components/charts/groupMarks';
import { PriceChart } from '@/components/charts/PriceChart';
import { DividendsCard } from '@/features/markets/components/DividendsCard';
import { dividendReminders } from '@/features/notifications/hooks/dividendReminders';
import { dividendNews } from '@/lib/dividends/dividendNews';
import { sessionsBefore } from '@/lib/dividends/sessionsBefore';

jest.mock('@/lib/dates/cairoToday', () => ({ cairoToday: () => '2026-12-24' }));

jest.mock('react-native-gesture-handler', () => {
  const pan: unknown = new Proxy({}, { get: () => () => pan });
  return { Gesture: { Pan: () => pan }, GestureDetector: ({ children }: { children: unknown }) => children };
});

const dividend = (exDay: string, firstSeenOn = '2026-12-01'): FavouriteDividendDto => ({ code: 'EFIH', name: 'إي فاينانس', exDay, amount: 0.1137, firstSeenOn });

it('counts sessions and not days, so a Sunday dividend is told on Wednesday', () => {
  expect(sessionsBefore('2026-12-27', 2)).toBe('2026-12-23');
  expect(sessionsBefore('2026-12-30', 2)).toBe('2026-12-28');
});

it('tells once when it appears and once when it is near', () => {
  expect(dividendNews([dividend('2026-12-28')], '2026-12-24').map((x) => x.kind)).toEqual(['soon']);
  expect(dividendNews([dividend('2027-03-29', '2026-12-23')], '2026-12-24').map((x) => x.kind)).toEqual(['new']);
  expect(dividendNews([dividend('2027-03-29'), dividend('2026-12-24'), dividend('2026-12-01')], '2026-12-24')).toEqual([]);
});

it('reminds the phone only of days still ahead', () => {
  expect(dividendReminders([dividend('2026-12-27'), dividend('2026-12-29'), dividend('2027-03-29')]).map((x) => [x.id, x.on])).toEqual([['dividend-EFIH-2026-12-29', '2026-12-27'], ['dividend-EFIH-2027-03-29', '2027-03-25']]);
});

it('joins marks that would touch and keeps the others apart', () => {
  expect(groupMarks([10, 18, 60], (x) => x, 14)).toEqual([{ x: 18, events: [10, 18] }, { x: 60, events: [60] }]);
});

it('shows the coming dividend first, with four digits, then the last one', async () => {
  await render(<DividendsCard dividends={[{ exDay: '2026-12-28', amount: 0.1137, paidOn: '2026-12-30', yieldPct: 0.5 }, { exDay: '2026-06-25', amount: 0.119, paidOn: '2026-06-29', yieldPct: 0.5 }]} />);
  const text = JSON.stringify(screen.toJSON());
  expect(text.indexOf('التوزيع الجاي')).toBeGreaterThan(-1);
  expect(text.indexOf('التوزيع الجاي')).toBeLessThan(text.indexOf('آخر توزيع'));
  expect(text).toContain('0.1137');
  expect(text).toContain('من اليوم ده السهم بيتباع من غيره');
});

it('reads the events of the chart aloud and draws nothing for a chart without them', async () => {
  const chart: ChartDto = { range: 'month', changePct: 1, low: 10, high: 12, t: ['2026-12-01', '2026-12-08', '2026-12-20'], v: [10, 11, 12], events: [{ t: '2026-12-08', kind: 'split', ratio: 0.5 }] };
  const view = await render(<PriceChart chart={chart} />);
  expect(screen.getByTestId('price-chart').props.accessibilityLabel).toMatch(/كل 100 سهم بقوا حوالي .*200/);
  await fireEvent(screen.getByTestId('price-chart'), 'layout', { nativeEvent: { layout: { width: 300 } } });
  expect(screen.getAllByTestId('chart-mark')).toHaveLength(1);
  await view.rerender(<PriceChart chart={{ ...chart, events: undefined }} />);
  expect(screen.queryByTestId('chart-mark')).toBeNull();
});

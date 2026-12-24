import type { RankDto } from '@meezan/core/contracts/market/RankDto';
import type { OptimizeDto } from '@meezan/core/contracts/market/OptimizeDto';
import { fireEvent, render, screen } from '@testing-library/react-native';
import { ModelTable } from '@/features/portfolio/components/ModelTable';
import { RankStep } from '@/features/portfolio/components/RankStep';
import { ar } from '@/lib/i18n/ar';
import { en } from '@/lib/i18n/en';

const rank: RankDto = {
  safeRate: 20,
  refused: [{ ticker: 'EGBE', name: 'المصري الخليجي', reason: 'foreignCurrency' }],
  rows: [
    { ticker: 'HDBK', name: 'التعمير والإسكان', expectedReturn: 51, volatility: 39, beta: 0.61, reward: 0.84, marketPlace: 2 },
    { ticker: 'ABUK', name: 'أبو قير', expectedReturn: 9.8, volatility: 40, beta: 0.59, reward: -0.2, marketPlace: 1 },
  ],
};

it('says why each share stands where it does, and who was left out', async () => {
  const keep = jest.fn();
  await render(<RankStep rank={rank} kept="HDBK" onKeep={keep} />);
  const text = JSON.stringify(screen.toJSON());
  expect(text).toContain('الأعلى في الحساب');
  expect(text).toContain('أقل من البديل الآمن');
  expect(text).toContain('سعره مش بالجنيه');
  await fireEvent.press(screen.getByTestId('rank-ABUK'));
  expect(keep).toHaveBeenCalledWith(rank.rows[1]);
});

it('puts both models side by side, each with its own shares', async () => {
  const model = { used: 9000, cash: 1000, expectedReturn: 37.5, volatility: 25.7, sharpe: 0.75, fallback: false };
  const row = (percent: number, shares: number) => [{ ticker: 'COMI', name: 'التجاري الدولي', percent, shares, cost: 0 }];
  const split: OptimizeDto = { ...model, rows: row(18, 3), correlated: { ...model, rows: row(30, 0), sharpe: 0.81 }, skipped: [], refused: [], safeRate: 20 };
  await render(<ModelTable split={split} />);
  const text = JSON.stringify(screen.toJSON());
  ['18%', '30%', '0.75', '0.81', 'المبلغ أقل من سعر السهم'].forEach((x) => expect(text).toContain(x));
});

/** The app orders what the user chose; it may not advise on a single share. */
it('never tells anyone to buy', () => {
  const words = (dictionary: Record<string, string>) => Object.entries(dictionary).filter(([key]) => /^(rank|sectors|simplifier|refused)\./.test(key)).map(([, text]) => text);
  expect(words(ar).filter((x) => /اشتري|الأحسن|أحسن سهم|ننصح/.test(x))).toEqual([]);
  expect(words(en).filter((x) => /\bbuy (this|it)|\bbest\b|recommend/i.test(x))).toEqual([]);
});

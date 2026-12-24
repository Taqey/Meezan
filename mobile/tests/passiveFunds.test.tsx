import { fireEvent, render, screen } from '@testing-library/react-native';
import { router } from 'expo-router';
import { indexNumber, isPassive } from '@/features/markets/hooks/byIndex';
import { FundTreeScreen } from '@/features/markets/screens/FundTreeScreen';
import { fundCategories, fundDetail, fundOf, fundsIn } from '@/lib/mock/market';

const mockAll = fundCategories('ar');
let mockCategory = 'equity-passive';
jest.mock('expo-router', () => ({ router: { push: jest.fn() }, useLocalSearchParams: () => ({ category: mockCategory }) }));
jest.mock('react-native-safe-area-context', () => ({ useSafeAreaInsets: () => ({ top: 0, bottom: 0, left: 0, right: 0 }) }));
jest.mock('@/features/markets/hooks/useMarket', () => ({ useFundCategories: () => ({ data: mockAll, isPending: false, isError: false }) }));

const pushed = () => (router.push as jest.Mock).mock.calls.at(-1)?.[0];

it('holds every passive fund on the leaf of one index', () => {
  const leaves = mockAll.filter((x) => x.parent === 'equity-passive');
  expect(leaves.map((x) => [x.name, x.count])).toEqual([['EGX 30', 2], ['EGX 33', 3], ['EGX 70', 4], ['EGX 100', 1], ['EGX 35 LV', 3]]);
  expect(fundsIn('equity-passive')).toHaveLength(13);
  expect(fundsIn('eq-all').filter((f) => f.category.startsWith('equity-passive'))).toHaveLength(13);
  expect(leaves.map(indexNumber)).toEqual(['30', '33', '70', '100', '35']);
  const fund = fundOf('BWA');
  expect(fund && fundDetail(fund, 'ar').category).toBe('EGX 33');
});

it('counts the seven funds the owner made active', () => {
  const active = fundsIn('eq-active');
  expect(active).toEqual(expect.arrayContaining(['ATE', 'AXF', 'BEF', 'BM4', 'EBK', 'NHE', 'TAM'].map((code) => expect.objectContaining({ code }))));
  const equity = mockAll.filter((x) => x.parent === 'equity' && x.slug !== 'eq-all').reduce((sum, x) => sum + x.count, 0);
  expect(equity).toBe(mockAll.find((x) => x.slug === 'equity')?.count);
});

it('knows what is passive', () => {
  expect(['equity-passive', 'equity-passive-egx70'].every((slug) => isPassive(mockAll, slug))).toBe(true);
  expect(['equity', 'eq-active', undefined].some((slug) => isPassive(mockAll, slug))).toBe(false);
});

it('opens the funds of an index at once, even when it has both kinds', async () => {
  mockCategory = 'equity-passive';
  const mixed = mockAll.find((x) => x.slug === 'equity-passive-egx70');
  if (mixed) mixed.shariahCount = 1;
  await render(<FundTreeScreen />);
  await fireEvent.press(screen.getByTestId('category-equity-passive-egx70'));
  expect(pushed()).toEqual({ pathname: '/markets/funds/list', params: { category: 'equity-passive-egx70' } });
});

it('still asks Shariah or conventional for active funds', async () => {
  mockCategory = 'equity';
  await render(<FundTreeScreen />);
  await fireEvent.press(screen.getByTestId('category-eq-active'));
  expect(pushed()).toEqual({ pathname: '/markets/funds', params: { category: 'eq-active' } });
  await fireEvent.press(screen.getByTestId('category-equity-passive'));
  expect(pushed()).toEqual({ pathname: '/markets/funds', params: { category: 'equity-passive' } });
});

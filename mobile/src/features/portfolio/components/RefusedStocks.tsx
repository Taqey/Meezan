import type { RefusedStockDto } from '@meezan/core/contracts/market/RefusedStockDto';
import { View } from 'react-native';
import { Hint } from '@/components/ui/Hint';
import { isolateName } from '@/lib/i18n/isolateName';
import { useLocale } from '@/providers/useLocale';

/** Shares that were left out of the calculation, each with its reason. */
export function RefusedStocks({ refused }: { refused: readonly RefusedStockDto[] }) {
  const { t } = useLocale();
  if (!refused.length) return null;
  return <View testID="refused" style={{ marginTop: 8 }}>{refused.map((x) => <Hint key={x.ticker} text={t(`refused.${x.reason}`, { name: isolateName(x.name) })} />)}</View>;
}

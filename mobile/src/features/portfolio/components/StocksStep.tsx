import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import type { UseQueryResult } from '@tanstack/react-query';
import { View } from 'react-native';
import { ChoiceBox } from '@/components/ui/ChoiceBox';
import { ListBones } from '@/components/ui/ListBones';
import { Load } from '@/components/ui/Load';
import { Logo } from '@/components/ui/Logo';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';

interface StocksStepProps {
  stocks: UseQueryResult<StockRowDto[]>;
  chosen: readonly string[];
  onToggle(ticker: string): void;
}

/** The shares of one sector, largest first. The user chooses which to put side by side. */
export function StocksStep({ stocks, chosen, onToggle }: StocksStepProps) {
  return (
    <Load query={stocks} bones={<ListBones rows={8} rowHeight={72} />}>
      {(list) => (
        <View style={{ gap: 8, marginTop: 16 }}>
          {list.map((s) => {
            const on = chosen.includes(s.ticker);
            const color = on ? 'onAccent' : 'text';
            const price = s.price === undefined ? '' : formatNumber(s.price, 2, true);
            return (
              <ChoiceBox key={s.ticker} many on={on} testID={`flow-stock-${s.ticker}`} label={`${s.name}، ${s.ticker}، ${price}`} onPress={() => onToggle(s.ticker)} style={{ minHeight: 66, paddingHorizontal: 12, paddingVertical: 8 }}>
                <View style={{ flexDirection: 'row', alignItems: 'center', gap: 12 }}>
                  <Logo path={s.logo} name={s.ticker} />
                  <View style={{ flex: 1, minWidth: 0 }}>
                    <Txt size={17} weight="semibold" line={1.35} color={color}>{s.name}</Txt>
                    <Txt size={14.5} color={on ? 'onAccent' : 'muted'}>{s.ticker}</Txt>
                  </View>
                  <Txt size={16} weight="semibold" color={color}>{price}</Txt>
                </View>
              </ChoiceBox>
            );
          })}
        </View>
      )}
    </Load>
  );
}

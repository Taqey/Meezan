import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { View } from 'react-native';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { figureCode, figureKeys, figureOf } from '../hooks/stockFigures';
import type { FigureKey } from '../hooks/stockFigures';
import { useFigureText } from '../hooks/useFigureText';

/** Eight figures; tapping one explains it. */
export function FigureGrid({ stock, onOpen }: { stock: StockDetailDto; onOpen(key: FigureKey): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const text = useFigureText();
  return (
    <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8 }}>
      {figureKeys.map((key) => {
        const value = figureOf(stock, key);
        const growth = key === 'earnings' || key === 'revenue';
        const name = `${t(`figures.${key}`)}${figureCode[key] ? ` ${figureCode[key]}` : ''}`;
        const shown = value === undefined ? t('common.notAvailable') : text(key, value);
        return (
          <View key={key} style={{ flexBasis: '46%', flexGrow: 1 }}>
            <Tap onPress={() => onOpen(key)} label={`${name}: ${shown}`} testID={`figure-${key}`} style={{ flex: 1, minHeight: 92, borderRadius: 18, backgroundColor: c.surface, paddingHorizontal: 14, paddingVertical: 12, justifyContent: 'center', gap: 2 }}>
              <Txt size={15} color="muted">{name}</Txt>
              <Txt size={value === undefined ? 16 : 21} weight={value === undefined ? 'medium' : 'display'} color={value === undefined ? 'muted' : growth ? (value > 0 ? 'positive' : value < 0 ? 'negative' : 'text') : 'text'}>{shown}</Txt>
            </Tap>
          </View>
        );
      })}
    </View>
  );
}

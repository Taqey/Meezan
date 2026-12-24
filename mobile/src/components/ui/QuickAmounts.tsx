import { View } from 'react-native';
import { formatNumber } from '@/lib/format/formatNumber';
import { Chip } from './Chip';

/** Four ready amounts above the number pad. */
export function QuickAmounts({ amounts, onPick }: { amounts: readonly number[]; onPick(value: number): void }) {
  return (
    <View style={{ flexDirection: 'row', gap: 8, marginBottom: 8, alignSelf: 'stretch' }}>
      {amounts.map((amount) => <Chip key={amount} title={formatNumber(amount)} onPress={() => onPick(amount)} size={15} tight style={{ flex: 1, minHeight: 44, paddingHorizontal: 4 }} />)}
    </View>
  );
}

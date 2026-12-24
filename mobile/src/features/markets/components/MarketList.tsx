import type { ReactElement, ReactNode } from 'react';
import { FlatList, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Spinner } from '@/components/ui/Spinner';
import { goBack } from '@/lib/nav/goBack';
import { useTheme } from '@/providers/useTheme';

interface MarketListProps<T> {
  items: readonly T[];
  keyOf(item: T): string;
  row(item: T): ReactNode;
  /** Title, search and bars above the rows. */
  top: ReactElement;
  empty: ReactElement | null;
  more: { has: boolean; loading: boolean; load(): void };
  endText?: string;
}

/** A long list in one soft box. The next screenful is asked for before the end is reached. */
export function MarketList<T>({ items, keyOf, row, top, empty, more, endText }: MarketListProps<T>) {
  const { c } = useTheme();
  const edge = useSafeAreaInsets();
  const last = items.length - 1;
  return (
    <View style={{ flex: 1, backgroundColor: c.bg, paddingTop: edge.top }}>
      <View style={{ paddingHorizontal: 24 }}><Header onBack={goBack} /></View>
      <FlatList
        testID="market-list" data={items} keyExtractor={keyOf} initialNumToRender={8} maxToRenderPerBatch={6} windowSize={5} keyboardShouldPersistTaps="handled" showsVerticalScrollIndicator={false} contentContainerStyle={{ paddingBottom: edge.bottom + 28 }}
        onEndReachedThreshold={1} onEndReached={() => { if (more.has && !more.loading) more.load(); }} ListHeaderComponent={<View style={{ paddingHorizontal: 24 }}>{top}</View>} ListEmptyComponent={<View style={{ paddingHorizontal: 24 }}>{empty}</View>}
        ListFooterComponent={more.loading ? <View style={{ alignItems: 'center', padding: 16 }}><Spinner color="muted" /></View> : !more.has && items.length > 7 && endText ? <Hint center text={endText} style={{ marginHorizontal: 24 }} /> : undefined}
        renderItem={({ item, index }) => (
          <View style={{ marginHorizontal: 10, backgroundColor: c.surface, overflow: 'hidden', borderTopWidth: index ? 1 : 0, borderTopColor: c.separator, borderTopLeftRadius: index ? 0 : 20, borderTopRightRadius: index ? 0 : 20, borderBottomLeftRadius: index === last ? 20 : 0, borderBottomRightRadius: index === last ? 20 : 0 }}>{row(item)}</View>
        )}
      />
    </View>
  );
}

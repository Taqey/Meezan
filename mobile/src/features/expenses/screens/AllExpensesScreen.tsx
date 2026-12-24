import { useLocalSearchParams } from 'expo-router';
import { FlatList, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { ExpenseFeed } from '@/components/money/ExpenseFeed';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { ListBones } from '@/components/ui/ListBones';
import { Spinner } from '@/components/ui/Spinner';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useDates } from '@/lib/dates/useDates';
import { useCategories } from '@/lib/expenses/useCategories';
import { useMoney } from '@/lib/preferences/useMoney';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { useExpensePages } from '../hooks/useExpensePages';

export function AllExpensesScreen() {
  const { c } = useTheme();
  const { t } = useLocale();
  const dates = useDates();
  const money = useMoney();
  const edge = useSafeAreaInsets();
  const { categoryId } = useLocalSearchParams<{ categoryId?: string }>();
  const id = categoryId ? Number(categoryId) : undefined;
  const { byId } = useCategories();
  const { query, days } = useExpensePages(id);
  return (
    <View style={{ flex: 1, backgroundColor: c.bg, paddingTop: edge.top, paddingHorizontal: 24 }}>
      <Header onBack={goBack} />
      <FlatList
        data={days} keyExtractor={(d) => d.day} showsVerticalScrollIndicator={false} contentContainerStyle={{ paddingBottom: edge.bottom + 28 }} onEndReachedThreshold={0.8} onEndReached={() => { if (query.hasNextPage && !query.isFetchingNextPage) void query.fetchNextPage(); }}
        ListHeaderComponent={<><HiddenBanner /><Title title={(id === undefined ? undefined : byId(id)?.name) ?? t('expenses.allTitle')} note={t('expenses.allNote')} /></>}
        ListEmptyComponent={query.isError ? <Trouble error={query.error} retry={() => void query.refetch()} /> : query.isPending ? <View style={{ marginTop: 18 }}><ListBones rows={8} rowHeight={52} /></View> : <Txt style={{ marginTop: 20 }}>{t('expenses.allNone')}</Txt>}
        ListFooterComponent={query.isFetchingNextPage ? <View style={{ alignItems: 'center', padding: 16 }}><Spinner color="muted" /></View> : undefined}
        renderItem={({ item }) => (
          <View>
            <View style={{ flexDirection: 'row', justifyContent: 'space-between', marginTop: 18, marginBottom: 6, marginHorizontal: 6 }}><Txt size={15.5} weight="semibold" color="muted">{dates.withWeekday(item.day)}</Txt><Txt size={15.5} weight="semibold" color="muted">{money(item.total)}</Txt></View>
            <ExpenseFeed items={item.items} showDay={false} />
          </View>
        )}
      />
    </View>
  );
}

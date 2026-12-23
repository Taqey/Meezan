import type { CategoryDto } from '@meezan/core/contracts/money/CategoryDto';
import { useState } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Field } from '@/components/ui/Field';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { searchCategories } from '@/lib/expenses/searchCategories';
import { useCategories } from '@/lib/expenses/useCategories';
import { isolateName } from '@/lib/i18n/isolateName';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { CategoryGroup } from './CategoryGroup';

interface KindSheetProps {
  open: boolean;
  onClose(): void;
  selected?: number;
  /** `note` keeps the user's own words when nothing matched. */
  onPick(id: number, note?: string): void;
}

/** Every kind of expense: two letters find it, or a category opens in place. */
export function KindSheet({ open, onClose, selected, onPick }: KindSheetProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const { all, parents, childrenOf, parentOf } = useCategories();
  const [query, setQuery] = useState('');
  const [opened, setOpened] = useState<number | null>(null);
  const pick = (id: number, note?: string) => { onPick(id, note); setQuery(''); onClose(); };
  const found = searchCategories(query, all);
  const misc = all.find((x) => x.slug === 'misc') ?? all[all.length - 1];
  const box = (category: CategoryDto) => (
    <Tap key={category.id} testID={`category-${category.slug}`} label={category.name} state={{ expanded: false }} onPress={() => { const items = childrenOf(category.id); const only = items.length === 1 ? items[0] : undefined; if (only) pick(only.id); else setOpened(category.id); }} style={{ flexBasis: '47%', flexGrow: 1, minHeight: 74, borderRadius: 20, backgroundColor: c.sheetField, paddingHorizontal: 18, justifyContent: 'center' }}>
      <Txt size={18} weight="display">{category.name}</Txt>
    </Tap>
  );
  return (
    <BottomSheet open={open} onClose={onClose} title={t('entry.what')} tall>
      <Field label={t('entry.search')} value={query} onChange={(v) => { setQuery(v); setOpened(null); }} surface="sheetField" testID="kind-search" />
      <View style={{ marginTop: 12, gap: 10, flexDirection: 'row', flexWrap: 'wrap' }}>
        {!query.trim() ? parents.map((p) => (p.id === opened ? <CategoryGroup key={p.id} category={p} items={childrenOf(p.id)} selected={selected} onPick={(x) => pick(x.id)} onClose={() => setOpened(null)} /> : box(p)))
          : found.length ? found.map((x) => (
            <Tap key={x.id} onPress={() => pick(x.id)} ripple="accent" label={`${x.name}، ${parentOf(x.id)?.name ?? ''}`} testID={`hit-${x.slug}`} style={{ width: '100%', minHeight: 58, borderRadius: 18, backgroundColor: c.sheetField, paddingHorizontal: 18, flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>
              <Txt weight="semibold">{x.name}</Txt><Txt size={15} color="muted">{parentOf(x.id)?.name}</Txt>
            </Tap>
          )) : (
            <View style={{ alignItems: 'flex-start' }}><Txt>{t('entry.notFound', { name: isolateName(query.trim()) })}</Txt>{misc ? <LinkBtn title={t('entry.saveAs')} onPress={() => pick(misc.id, query.trim())} /> : null}</View>
          )}
      </View>
    </BottomSheet>
  );
}

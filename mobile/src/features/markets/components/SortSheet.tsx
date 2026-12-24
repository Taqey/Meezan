import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Icon } from '@/components/ui/icons/Icon';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

export interface SortOption<T extends string> {
  key: T;
  title: string;
  note: string;
  /** How many have no number and go to the end. */
  without?: string;
}

export function SortSheet<T extends string>({ open, onClose, options, value, onChange }: { open: boolean; onClose(): void; options: readonly SortOption<T>[]; value: T; onChange(key: T): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <BottomSheet open={open} onClose={onClose} title={t('sort.title')}>
      <View accessibilityRole="radiogroup" style={{ gap: 8, paddingTop: 6 }}>
        {options.map((o) => {
          const on = o.key === value;
          const color = on ? 'onPrimary' : 'muted';
          return (
            <Tap key={o.key} onPress={() => { onChange(o.key); onClose(); }} role="radio" state={{ checked: on }} label={`${o.title}. ${o.note}`} testID={`sort-${o.key}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 12, minHeight: 60, paddingHorizontal: 16, paddingVertical: 9, borderRadius: 18, backgroundColor: on ? c.primary : c.sheetField }}>
              <View style={{ flex: 1 }}><Txt weight="semibold" line={1.4} color={on ? 'onPrimary' : 'text'}>{o.title}</Txt><Txt size={14.5} color={color}>{o.note}</Txt>{o.without ? <Txt size={14.5} color={color}>{o.without}</Txt> : null}</View>
              {on ? <Icon name="check" size={20} color="onPrimary" /> : null}
            </Tap>
          );
        })}
      </View>
    </BottomSheet>
  );
}

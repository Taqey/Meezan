import type { CategoryDto } from '@meezan/core/contracts/money/CategoryDto';
import { View } from 'react-native';
import { Chip } from '@/components/ui/Chip';
import { Enter } from '@/components/ui/Enter';
import { Icon } from '@/components/ui/icons/Icon';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { alpha } from '@/lib/theme/alpha';
import { useTheme } from '@/providers/useTheme';

/** The open category: full width, green, with its subtypes inside. */
export function CategoryGroup({ category, items, selected, onPick, onClose }: { category: CategoryDto; items: readonly CategoryDto[]; selected?: number; onPick(item: CategoryDto): void; onClose(): void }) {
  const { c } = useTheme();
  return (
    <View style={{ width: '100%', borderRadius: 24, backgroundColor: c.accent, paddingHorizontal: 16, paddingTop: 8, paddingBottom: 18 }}>
      <Tap onPress={onClose} ripple={false} label={category.name} state={{ expanded: true }} style={{ minHeight: 52, flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>
        <Txt size={21} weight="display" color="onAccent">{category.name}</Txt><Icon name="collapse" size={24} color="onAccent" />
      </Tap>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8 }}>
        {items.map((item, i) => {
          const on = item.id === selected;
          return (
            <Enter key={item.id} at={i} from="below" distance={14}>
              <View style={{ borderRadius: 99, backgroundColor: on ? c.onAccent : alpha(c.onAccent, 0.12) }}>
                <Tap onPress={() => onPick(item)} ripple="onAccent" label={item.name} state={{ selected: on }} testID={`kind-${item.slug}`} style={{ minHeight: 46, borderRadius: 99, paddingHorizontal: 16, justifyContent: 'center' }}><Txt size={16} weight="semibold" color={on ? 'accent' : 'onAccent'}>{item.name}</Txt></Tap>
              </View>
            </Enter>
          );
        })}
      </View>
    </View>
  );
}

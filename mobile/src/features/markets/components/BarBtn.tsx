import { View } from 'react-native';
import { Icon } from '@/components/ui/icons/Icon';
import type { IconName } from '@/components/ui/icons/iconPaths';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useTheme } from '@/providers/useTheme';

/** Sort and filter above a list. */
export function BarBtn({ icon, title, label, on, grow, onPress, testID }: { icon: IconName; title: string; label: string; on?: boolean; grow?: boolean; onPress(): void; testID: string }) {
  const { c } = useTheme();
  return (
    <View style={grow ? { flex: 1 } : undefined}>
      <Tap onPress={onPress} label={label} testID={testID} style={{ flexDirection: 'row', alignItems: 'center', gap: 8, minHeight: 48, paddingHorizontal: 14, borderRadius: 16, backgroundColor: on ? c.primary : c.field }}>
        <Icon name={icon} size={20} color={on ? 'onPrimary' : 'muted'} /><Txt size={16} weight="semibold" color={on ? 'onPrimary' : 'text'} style={{ flexShrink: 1 }}>{title}</Txt>
      </Tap>
    </View>
  );
}

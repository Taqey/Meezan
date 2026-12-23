import { View } from 'react-native';
import { alpha } from '@/lib/theme/alpha';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';
import { Txt } from '../Txt';
import { Icon } from './Icon';
import { iconHues } from './iconHues';
import { iconKinds } from './iconKinds';
import type { IconKind } from './iconKinds';
import { iconPaths } from './iconPaths';
import type { IconName } from './iconPaths';

interface IconTileProps {
  kind?: IconKind;
  /** An icon name sent by the server. */
  name?: string;
  /** Two or three characters instead of an icon, for indices. */
  label?: string;
  inverted?: boolean;
}

/** Every category has its own icon and hue. */
export function IconTile({ kind, name, label, inverted }: IconTileProps) {
  const { c } = useTheme();
  const known = name && name in iconPaths ? (name as IconName) : undefined;
  const [icon, hue] = kind ? iconKinds[kind] : [known ?? ('layers' as IconName), label ? 3 : (known && iconHues[known]) ?? 6];
  const color = `hue${hue}` as keyof Palette;
  return (
    <View style={{ width: 42, height: 42, borderRadius: 13, backgroundColor: c.raised, overflow: 'hidden' }}>
      <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center', backgroundColor: inverted ? c.primary : alpha(c[color], 0.13) }}>
        {label ? <Txt size={15} weight="display" color={color}>{label}</Txt> : <Icon name={icon} size={22} color={inverted ? 'onPrimary' : color} />}
      </View>
    </View>
  );
}

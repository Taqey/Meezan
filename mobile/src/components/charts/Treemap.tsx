import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';
import { useMemo, useState } from 'react';
import { View } from 'react-native';
import { formatPercent } from '@/lib/format/formatPercent';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Ltr } from '../ui/Ltr';
import { Tap } from '../ui/Tap';
import { Txt } from '../ui/Txt';
import { heatColor } from './heatColor';
import { squarify } from './squarify';

interface TreemapProps {
  tiles: readonly MapTileDto[];
  onPress(key: string): void;
  /** Opens the plain list: the smallest ones fold into one tile. */
  onRest(): void;
  /** Whether the short key or the full name leads. */
  lead: 'key' | 'name';
  leadOf?: (tile: MapTileDto) => string;
}

const TOUCH = 44;

export function Treemap({ tiles, onPress, onRest, lead, leadOf }: TreemapProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const [width, setWidth] = useState(0);
  const height = Math.round(width * 1.34);
  const placed = useMemo(() => {
    if (!width) return [];
    const sorted = tiles.filter((x) => x.size > 0).sort((a, b) => b.size - a.size);
    const total = sorted.reduce((sum, x) => sum + x.size, 0);
    for (let count = sorted.length; ; count--) {
      const rest = sorted.slice(count).reduce((sum, x) => sum + x.size, 0);
      const folded = tiles.length - count;
      const items: { item: MapTileDto | number; size: number }[] = sorted.slice(0, count).map((item) => ({ item, size: item.size }));
      if (folded) items.push({ item: folded, size: Math.max(rest, total * 0.025) });
      const out = squarify(items.sort((a, b) => b.size - a.size), width, height);
      if (count <= 2 || out.every((q) => q.width >= TOUCH && q.height >= TOUCH)) return out;
    }
  }, [height, tiles, width]);
  return (
    <View>
      <Ltr onLayout={(e) => setWidth(e.nativeEvent.layout.width)} style={{ height: height || 440, borderRadius: 20, overflow: 'hidden', marginTop: 4 }}>
        {placed.map(({ item, ...q }) => {
          const tile = typeof item === 'number' ? null : item;
          const head = tile ? (leadOf?.(tile) ?? (lead === 'key' ? tile.key : tile.name)) : t('map.rest', { n: String(item) });
          const size = Math.max(13, Math.min(22, lead === 'name' ? q.width / 7 : q.width / 4.4, q.height / 2.2));
          const change = tile?.changePct;
          return (
            <View key={tile?.key ?? 'rest'} style={{ position: 'absolute', start: q.x, top: q.y, width: q.width, height: q.height, padding: 1.5 }}>
              <Tap
                onPress={() => (tile ? onPress(tile.key) : onRest())} scale={0.95} ripple="tileText" label={tile ? `${tile.name}، ${change === undefined ? '' : formatPercent(change, { sign: true })}` : t('map.restLabel')}
                style={{ flex: 1, borderRadius: 5, backgroundColor: c[heatColor(change)], alignItems: 'center', justifyContent: 'center', paddingHorizontal: 3 }}
              >
                <Txt size={size} weight="semibold" color="tileText" align="center" line={1.2} numberOfLines={lead === 'name' ? 3 : 1} maxFontSizeMultiplier={1}>{head}</Txt>
                {tile && lead === 'key' && tile.name !== head && q.width > 112 && q.height > 92 ? <Txt size={13} color="tileText" align="center" line={1.3} numberOfLines={2} maxFontSizeMultiplier={1}>{tile.name}</Txt> : null}
                {change !== undefined && q.height > size * (lead === 'name' ? 4.6 : 2.7) ? <Txt size={Math.max(13, size * 0.72)} color="tileText" align="center" line={1.2} maxFontSizeMultiplier={1}>{formatPercent(change, { sign: true })}</Txt> : null}
              </Tap>
            </View>
          );
        })}
      </Ltr>
      <Txt size={14.5} color="muted" align="center" style={{ marginTop: 8 }}>{t('map.legend')}</Txt>
    </View>
  );
}

import { Linking, Pressable, View } from 'react-native';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { Txt } from './Txt';

export interface SourceItem {
  label: TextKey;
  url: string;
}

/** Authoritative external references rendered as accessible, clickable links. */
export function SourceLinks({ items }: { items: readonly SourceItem[] }) {
  const { t } = useLocale();
  return (
    <View style={{ gap: 8, marginTop: 8 }}>
      <Txt size={14.5} weight="semibold" color="muted">{t('plan.how.sources')}</Txt>
      {items.map((item) => (
        <Pressable
          key={item.url}
          accessibilityRole="link"
          accessibilityLabel={t(item.label)}
          onPress={() => void Linking.openURL(item.url)}
          style={({ pressed }) => ({ opacity: pressed ? 0.65 : 1, paddingVertical: 2 })}
        >
          <Txt size={14.5} color="accent" style={{ textDecorationLine: 'underline' }}>{t(item.label)}</Txt>
        </Pressable>
      ))}
    </View>
  );
}

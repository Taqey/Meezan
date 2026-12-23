import { router } from 'expo-router';
import { View } from 'react-native';
import { Icon } from '@/components/ui/icons/Icon';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** The single next step, always one tap away. */
export function AssistantCard({ text }: { text: string }) {
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <Tap onPress={() => router.navigate('/assistant')} testID="assistant-card" label={`${t('home.assistant')}: ${text}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 12, borderRadius: 22, backgroundColor: c.surface, paddingHorizontal: 18, paddingVertical: 14, marginBottom: 12 }}>
      <IconTile kind="assistant" />
      <View style={{ flex: 1 }}><Txt size={18} weight="semibold">{t('home.assistant')}</Txt><Txt size={15} color="muted">{text}</Txt></View>
      <Icon name="chevron" size={18} color="muted" flip />
    </Tap>
  );
}

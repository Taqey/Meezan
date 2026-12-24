import type { Lang } from '@meezan/core/contracts/common/Lang';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Choice } from '@/components/ui/Choice';
import { Txt } from '@/components/ui/Txt';
import { ar } from '@/lib/i18n/ar';
import { en } from '@/lib/i18n/en';
import { useSettingsSync } from '@/lib/preferences/useSettingsSync';
import { useLocale } from '@/providers/useLocale';

/** Each language is written in itself. */
const NAMES: readonly [Lang, string][] = [['ar', ar['profile.languageNow']], ['en', en['profile.languageNow']]];

export function LanguageSheet({ open, onClose }: { open: boolean; onClose(): void }) {
  const { t, lang } = useLocale();
  const change = useSettingsSync();
  return (
    <BottomSheet open={open} onClose={onClose} title={t('profile.language')}>
      <Txt>{t('profile.languageNote')}</Txt>
      <View style={{ gap: 12, marginTop: 16 }}>{NAMES.map(([key, name]) => <Choice key={key} on={lang === key} title={name} onPress={() => { change({ lang: key }); onClose(); }} />)}</View>
    </BottomSheet>
  );
}

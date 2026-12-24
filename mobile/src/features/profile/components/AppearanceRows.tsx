import { Row } from '@/components/ui/Row';
import { SunMoonSwitch } from '@/components/ui/SunMoonSwitch';
import { Toggle } from '@/components/ui/Toggle';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useSettingsSync } from '@/lib/preferences/useSettingsSync';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Choosing day or night by hand stops following the phone. */
export function AppearanceRows() {
  const { t } = useLocale();
  const { dark } = useTheme();
  const theme = usePreferences((s) => s.theme);
  const change = useSettingsSync();
  return (
    <>
      <Row testID="dark" title={t('profile.dark')} role="switch" state={{ checked: dark }} chevron={false} onPress={() => change({ theme: dark ? 'light' : 'dark' })} end={<SunMoonSwitch dark={dark} />} />
      <Toggle testID="system" title={t('profile.system')} note={t('profile.systemNote')} on={theme === 'system'} onChange={(on) => change({ theme: on ? 'system' : dark ? 'dark' : 'light' })} />
    </>
  );
}

import { Row } from '@/components/ui/Row';
import { SunMoonSwitch } from '@/components/ui/SunMoonSwitch';
import { useSettingsSync } from '@/lib/preferences/useSettingsSync';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Follows the phone until day or night is chosen here. */
export function AppearanceRows() {
  const { t } = useLocale();
  const { dark } = useTheme();
  const change = useSettingsSync();
  return (
    <Row testID="dark" title={t('profile.dark')} role="switch" state={{ checked: dark }} chevron={false} onPress={() => change({ theme: dark ? 'light' : 'dark' })} end={<SunMoonSwitch dark={dark} />} />
  );
}

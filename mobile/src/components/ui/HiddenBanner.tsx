import { usePreferences } from '@/lib/preferences/preferencesStore';
import type { Palette } from '@/lib/theme/palette';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Tap } from './Tap';
import { Txt } from './Txt';

/** Shown on personal pages while amounts are hidden; tapping it brings them back. */
export function HiddenBanner({ surface = 'field', color = 'text' }: { surface?: keyof Palette; color?: keyof Palette }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const { hideAmounts, update } = usePreferences();
  if (!hideAmounts) return null;
  return <Tap onPress={() => update({ hideAmounts: false })} label={t('hidden.banner')} style={{ minHeight: 44, borderRadius: 14, backgroundColor: c[surface], alignItems: 'center', justifyContent: 'center', marginTop: 2, marginBottom: 8 }}><Txt size={15} weight="semibold" color={color} align="center">{t('hidden.banner')}</Txt></Tap>;
}

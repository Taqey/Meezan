import { View } from 'react-native';
import { ApiError } from '@/lib/api/ApiError';
import { useLocale } from '@/providers/useLocale';
import { Btn } from './Btn';
import { Txt } from './Txt';

/** A failed load says why and offers another try. */
export function Trouble({ error, retry }: { error: unknown; retry(): void }) {
  const { t } = useLocale();
  const offline = error instanceof ApiError && error.status === 0;
  return (
    <View testID="trouble" accessibilityRole="alert" style={{ gap: 10, paddingVertical: 24 }}>
      <Txt size={20} weight="display">{t(offline ? 'state.offlineTitle' : 'state.errorTitle')}</Txt>
      <Txt color="muted">{offline ? t('state.offlineText') : error instanceof ApiError && error.message ? error.message : t('state.errorText')}</Txt>
      <Btn kind="second" title={t('state.retry')} onPress={retry} style={{ marginTop: 8 }} testID="retry" />
    </View>
  );
}

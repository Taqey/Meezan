import { useEffect, useState } from 'react';
import { View } from 'react-native';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Txt } from '@/components/ui/Txt';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';

const WAIT = 59;

export function ResendCode({ send }: { send(): Promise<void> }) {
  const { t } = useLocale();
  const [left, setLeft] = useState(WAIT);
  const [sent, setSent] = useState(false);
  useEffect(() => {
    if (left <= 0) return;
    const timer = setTimeout(() => { setLeft(left - 1); if (left < WAIT) setSent(false); }, 1000);
    return () => clearTimeout(timer);
  }, [left]);
  return (
    <View style={{ marginTop: 14, minHeight: 44, justifyContent: 'center', alignItems: 'flex-start' }}>
      {left > 0
        ? <Txt accessibilityLiveRegion="none">{sent ? t('code.sent') : t('code.wait', { time: isolate(`0:${String(left).padStart(2, '0')}`) })}</Txt>
        : <LinkBtn title={t('code.resend')} onPress={() => { void send().then(() => { setSent(true); setLeft(WAIT); }, () => undefined); }} style={{ marginStart: -6 }} />}
    </View>
  );
}

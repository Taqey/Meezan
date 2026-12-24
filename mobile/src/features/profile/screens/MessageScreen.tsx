import type { SupportMessageBody } from '@meezan/core/contracts/account/SupportMessageBody';
import Constants from 'expo-constants';
import { useState } from 'react';
import { Platform, TextInput, View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Chip } from '@/components/ui/Chip';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { fonts } from '@/lib/theme/fonts';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { useAccount } from '@/lib/queries/useAccount';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { profileApi } from '../api/profileApi';

const TOPICS: readonly SupportMessageBody['topic'][] = ['bug', 'wrongNumber', 'idea', 'other'];

export function MessageScreen() {
  const { t } = useLocale();
  const { c } = useTheme();
  const errorText = useErrorText();
  const email = useAccount().data?.email;
  const [topic, setTopic] = useState<SupportMessageBody['topic']>('bug');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const { phase, run } = useBusy();
  const send = () => {
    if (message.trim().length < 3) { setError(t('message.empty')); return; }
    void run(() => profileApi.support({ topic, message: message.trim(), about: `app ${Constants.expoConfig?.version ?? ''} ${Platform.OS}` }), () => { goBack(); toast(t('message.sent')); }, (cause) => setError(errorText(cause)));
  };
  return (
    <Screen testID="message-page" header={<Header onBack={goBack} />} footer={<Btn testID="next" title={t('message.send')} phase={phase} onPress={send} />}>
      <Title title={t('message.title')} />
      <View accessibilityRole="radiogroup" style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 10, marginTop: 16 }}>{TOPICS.map((x) => <Chip key={x} title={t(`message.${x}`)} on={topic === x} onPress={() => setTopic(x)} />)}</View>
      <Txt weight="semibold" style={{ marginTop: 18, marginBottom: 8 }}>{t('message.write')}</Txt>
      <TextInput
        testID="message" multiline maxLength={600} value={message} onChangeText={(v) => { setMessage(v); setError(''); }} accessibilityLabel={t('message.write')} selectionColor={c.accent} cursorColor={c.positive} textAlignVertical="top"
        style={{ minHeight: 160, borderRadius: 20, padding: 18, backgroundColor: error ? c.errorField : c.field, color: c.text, fontFamily: fonts.medium, fontSize: 18, lineHeight: 28, textAlign: 'start' as 'left' }}
      />
      {error ? <Txt accessibilityRole="alert" size={15.5} weight="semibold" color="negative" style={{ marginTop: 6 }}>{error}</Txt> : null}
      {email ? <Hint text={t('message.reply', { email })} /> : null}
    </Screen>
  );
}

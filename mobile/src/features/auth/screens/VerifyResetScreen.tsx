import { router } from 'expo-router';
import { CodeInput } from '@/components/ui/CodeInput';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useErrorText } from '@/lib/errors/useErrorText';
import { isolate } from '@/lib/i18n/isolate';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { ResendCode } from '../components/ResendCode';
import { useAuthFlow } from '../hooks/authFlowStore';

export function VerifyResetScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const { email, set } = useAuthFlow();
  return (
    <Screen header={<Header onBack={goBack} />} footer={<LinkBtn title={t('code.wrongEmail')} onPress={goBack} />}>
      <Title title={t('code.title')} note={t('code.sentTo', { email: isolate(email) })} />
      <CodeInput errorText={errorText} onCode={async (code) => { set(await authApi.verifyReset({ email, code })); }} onAccepted={() => router.replace('/new-password')} />
      <ResendCode send={() => authApi.forgot(email)} />
    </Screen>
  );
}

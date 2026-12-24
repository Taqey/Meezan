import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Disclosure } from '@/components/ui/Disclosure';
import { Header } from '@/components/ui/Header';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

const QUESTIONS = [1, 2, 3, 4, 5, 6] as const;

export function HelpScreen() {
  const { t } = useLocale();
  return (
    <Screen testID="help-page" header={<Header onBack={goBack} />} footer={<Btn testID="next" title={t('help.send')} onPress={() => router.push('/profile/message')} />}>
      <Title title={t('help.title')} />
      <View style={{ marginTop: 6 }}>{QUESTIONS.map((n) => <Disclosure key={n} title={t(`help.${n}.q`)}>{t(`help.${n}.a`)}</Disclosure>)}</View>
    </Screen>
  );
}

import type { LegalDocumentDto } from '@meezan/core/contracts/account/LegalDocumentDto';
import { useQuery } from '@tanstack/react-query';
import { useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Load } from '@/components/ui/Load';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { keys } from '@/lib/queries/keys';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';

/** Open to everyone: it is linked from sign-up too. */
export function LegalScreen() {
  const { t, lang } = useLocale();
  const params = useLocalSearchParams<{ kind: string }>();
  const kind: LegalDocumentDto['kind'] = params.kind === 'privacy' ? 'privacy' : 'terms';
  const document = useQuery({ queryKey: [...keys.legal, kind, lang], queryFn: ({ signal }) => profileApi.legal(kind, signal) });
  return (
    <Screen testID="legal-page" header={<Header onBack={goBack} />}>
      <Title title={t(`legal.${kind}`)} note={t(`legal.${kind}.note`)} />
      <Hint text={t('legal.draft')} />
      <Load query={document}>{({ sections }) => (
        <View style={{ gap: 16, marginTop: 14 }}>{sections.map((s) => <View key={s.title}><Txt accessibilityRole="header" size={18} weight="display">{s.title}</Txt><Txt line={1.6}>{s.body}</Txt></View>)}</View>
      )}</Load>
    </Screen>
  );
}

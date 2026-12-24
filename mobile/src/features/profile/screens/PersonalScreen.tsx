import { router } from 'expo-router';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';
import { ageOf } from '../hooks/ageOf';

export function PersonalScreen() {
  const { t } = useLocale();
  return (
    <Screen testID="personal-page" header={<Header onBack={goBack} />}>
      <Title title={t('personal.title')} note={t('personal.note')} />
      <Load query={useAccount()}>{({ email, details }) => (details ? (
        <Group style={{ marginTop: 18 }}>
          <Row testID="edit-name" title={t('personal.name')} value={`${details.firstName} ${details.lastName}`} onPress={() => router.push('/profile/edit/name')} />
          <Row testID="edit-age" title={t('personal.age')} value={String(ageOf(details.birthYear))} onPress={() => router.push('/profile/edit/age')} />
          <Row testID="edit-gender" title={t('personal.gender')} value={t(`gender.${details.gender}`)} onPress={() => router.push('/profile/edit/gender')} />
          <Row title={t('personal.email')} value={email} />
        </Group>
      ) : null)}</Load>
    </Screen>
  );
}

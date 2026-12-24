import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import { useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { useState } from 'react';
import type { ReactNode } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { ApiError } from '@/lib/api/ApiError';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { keys } from '@/lib/queries/keys';
import { useSession } from '@/lib/session/sessionStore';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';
import { useLegal } from '../hooks/useLegal';

/** What is accepted is the version that was offered here. When it changed meanwhile, the new texts are asked about again. */
export function ConsentStep({ details, onBack, middle }: { details: PersonalDetailsDto; onBack(): void; middle: ReactNode }) {
  const { t } = useLocale();
  const errorText = useErrorText();
  const client = useQueryClient();
  const terms = useLegal('terms');
  const privacy = useLegal('privacy');
  const [error, setError] = useState('');
  const { phase, run } = useBusy();
  const ready = !!terms.data && !!privacy.data;
  const failed = terms.isError || privacy.isError;
  const reload = () => { void client.invalidateQueries({ queryKey: keys.legal }); };
  const agree = () => {
    if (failed) { reload(); return; }
    if (!terms.data || !privacy.data) return;
    const versions = { acceptedTermsVersion: terms.data.version, acceptedPrivacyVersion: privacy.data.version };
    setError('');
    void run(() => profileApi.update({ ...details, ...versions }), () => { useDraftProfile.getState().clear(); void client.invalidateQueries({ queryKey: ['me'] }); useSession.getState().setNeedsDetails(false); }, (cause) => {
      const changed = cause instanceof ApiError && cause.code === 'termsRequired';
      if (changed) reload();
      setError(changed ? t('complete.changed') : errorText(cause));
    });
  };
  const message = error || (failed ? t('state.errorText') : '');
  return (
    <Screen testID="consent" header={<Header onBack={onBack} middle={middle} />} footer={<Btn testID="agree" title={t(failed ? 'state.retry' : 'complete.agree')} disabled={!ready && !failed} phase={phase} onPress={agree} />}>
      <Title title={t('complete.title')} note={t('complete.note')} />
      <Group style={{ marginTop: 20 }}>
        <Row testID="read-terms" title={t('legal.terms')} note={t('legal.terms.note')} onPress={() => router.push('/legal/terms')} />
        <Row testID="read-privacy" title={t('legal.privacy')} note={t('legal.privacy.note')} onPress={() => router.push('/legal/privacy')} />
      </Group>
      {message ? <Txt accessibilityRole="alert" size={15.5} weight="semibold" color="negative" style={{ marginTop: 12 }}>{message}</Txt> : null}
    </Screen>
  );
}

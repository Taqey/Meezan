import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useLock } from '@/lib/lock/lockStore';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { useOutbox } from '@/lib/offline/outboxStore';
import { userKv } from '@/lib/session/userKv';
import { useSignOut } from '@/lib/session/useSignOut';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { profileApi } from '../api/profileApi';

/** The password, then one last question. After the server says yes, nothing of the account stays on the phone. */
export function DeleteAccountScreen() {
  const { t } = useLocale();
  const { c } = useTheme();
  const errorText = useErrorText();
  const leave = useSignOut();
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [asking, setAsking] = useState(false);
  const { phase, run } = useBusy();
  const remove = () => void run(
    async () => { await profileApi.remove(password); await useLock.getState().turnOff(); },
    () => { useOutbox.getState().clear(); userKv.forget(); leave('deleted'); toast(t('delete.done')); },
    (cause) => { setAsking(false); setError(errorText(cause)); },
  );
  return (
    <Screen testID="delete-page" header={<Header onBack={goBack} />} footer={<><Btn testID="next" kind="danger" title={t('delete.go')} disabled={!password} onPress={() => setAsking(true)} /><LinkBtn title={t('delete.keep')} onPress={goBack} /></>}>
      <Title title={t('delete.title')} note={t('delete.note')} />
      <View style={{ marginTop: 14, borderRadius: 22, paddingHorizontal: 18, paddingVertical: 14, gap: 6, backgroundColor: c.errorField }}><Txt>{t('delete.1')}</Txt><Txt>{t('delete.2')}</Txt></View>
      <LinkBtn title={t('delete.download')} onPress={() => router.push('/profile/download')} style={{ alignSelf: 'flex-start' }} />
      <Field testID="current" secret latin label={t('password.label')} value={password} onChange={(v) => { setPassword(v); setError(''); }} error={error || undefined} autoComplete="current-password" />
      {/* An account made with Google has no password until one is set here. */}
      <LinkBtn title={t('delete.noPassword')} onPress={() => router.push('/forgot')} style={{ alignSelf: 'flex-start' }} />
      <BottomSheet bare open={asking} onClose={() => { if (phase === 'idle') setAsking(false); }} title={t('delete.sure')} footer={<><Btn testID="delete-yes" kind="danger" title={t('delete.go')} phase={phase} onPress={remove} /><LinkBtn title={t('delete.keep')} disabled={phase !== 'idle'} onPress={() => setAsking(false)} /></>}>
        <Txt>{t('delete.note')}</Txt>
      </BottomSheet>
    </Screen>
  );
}

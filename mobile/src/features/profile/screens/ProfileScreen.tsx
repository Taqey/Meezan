import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Toggle } from '@/components/ui/Toggle';
import { Txt } from '@/components/ui/Txt';
import { useLock } from '@/lib/lock/lockStore';
import { goBack } from '@/lib/nav/goBack';
import { useOutbox } from '@/lib/offline/outboxStore';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useSettingsSync } from '@/lib/preferences/useSettingsSync';
import { useAccount } from '@/lib/queries/useAccount';
import { useSignOut } from '@/lib/session/useSignOut';
import { useTour } from '@/lib/tour/tourStore';
import { useLocale } from '@/providers/useLocale';
import { ProfileTop } from '../components/ProfileTop';
import { AppearanceRows } from '../components/AppearanceRows';
import { LanguageSheet } from '../components/LanguageSheet';
import { useLockSwitch } from '../hooks/useLockSwitch';

export function ProfileScreen() {
  const { t, count } = useLocale();
  const account = useAccount();
  const locked = useLock((s) => s.enabled);
  const switchLock = useLockSwitch();
  const hidden = usePreferences((s) => s.hideAmounts);
  const change = useSettingsSync();
  const waiting = useOutbox((s) => s.waiting.length);
  const leave = useSignOut();
  const [sheet, setSheet] = useState<'language' | 'leave' | null>(null);
  const close = () => setSheet(null);
  const signOut = async () => { await useLock.getState().turnOff(); leave(); };
  return (
    <Screen testID="profile" header={<Header onBack={goBack} />}>
      <Load query={account}>{(me) => <ProfileTop account={me} />}</Load>
      <View>
        <Heading title={t('profile.security')} />
        <Group>
          <Row testID="password" title={t('profile.password')} onPress={() => router.push('/profile/password')} />
          <Row testID="two-factor" title={t('profile.twoFactor')} value={account.data ? t(account.data.twoFactorEnabled ? 'profile.on' : 'profile.off') : undefined} onPress={() => router.push('/profile/two-factor')} />
          <Toggle testID="lock" title={t('profile.lock')} note={t('profile.lockNote')} on={locked} onChange={switchLock} />
          {locked ? <Row title={t('profile.changePin')} onPress={() => router.push('/pin?intent=change')} /> : null}
        </Group>
      </View>
      <View>
        <Heading title={t('profile.preferences')} />
        <Group>
          <AppearanceRows />
          <Row testID="language" title={t('profile.language')} value={t('profile.languageNow')} onPress={() => setSheet('language')} />
          <Row title={t('profile.notices')} onPress={() => router.push('/notices/settings')} />
          <Toggle testID="hide" title={t('profile.hide')} note={t('profile.hideNote')} on={hidden} onChange={(hideAmounts) => change({ hideAmounts })} />
        </Group>
      </View>
      <View>
        <Heading title={t('profile.data')} />
        <Group>
          <Row testID="personal" title={t('profile.personal')} onPress={() => router.push('/profile/edit')} />
          <Row testID="download" title={t('profile.download')} onPress={() => router.push('/profile/download')} />
          <Row testID="tour" title={t('profile.tour')} onPress={() => { router.navigate('/home'); useTour.getState().start(); }} />
          <Row testID="help" title={t('profile.help')} onPress={() => router.push('/profile/help')} />
          <Row title={t('legal.terms')} onPress={() => router.push('/legal/terms')} />
          <Row title={t('legal.privacy')} onPress={() => router.push('/legal/privacy')} />
        </Group>
      </View>
      <Group style={{ marginTop: 20 }}>
        <Row testID="sign-out" title={t('profile.signOut')} chevron={false} onPress={() => setSheet('leave')} />
        <Row testID="delete" title={t('profile.delete')} titleColor="negative" onPress={() => router.push('/profile/delete')} />
      </Group>
      <LanguageSheet open={sheet === 'language'} onClose={close} />
      <BottomSheet bare open={sheet === 'leave'} onClose={close} title={t('profile.signOutTitle')} footer={<><Btn testID="sign-out-yes" title={t('profile.signOutYes')} onPress={() => void signOut()} /><LinkBtn title={t('common.back')} onPress={close} /></>}>
        <Txt>{t('profile.signOutNote')}</Txt>
        {waiting ? <Txt style={{ marginTop: 8 }}>{t('profile.signOutWaiting', { expenses: count('expense', waiting) })}</Txt> : null}
      </BottomSheet>
    </Screen>
  );
}

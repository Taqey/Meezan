import { useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { useCallback, useEffect } from 'react';
import { View } from 'react-native';
import { BrandMark } from '@/components/ui/BrandMark';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Tap } from '@/components/ui/Tap';
import { LOCK_TRIES, useLock } from '@/lib/lock/lockStore';
import { useSession } from '@/lib/session/sessionStore';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { PinStep } from '../components/PinStep';

/** Covers the app until the PIN or the fingerprint is right. */
export function UnlockScreen() {
  const { t } = useLocale();
  const client = useQueryClient();
  const { biometrics, tryBiometrics, isPin, tryPin, turnOff } = useLock();
  const scan = useCallback(() => void tryBiometrics(t('pin.prompt'), t('pin.enter')), [t, tryBiometrics]);
  useEffect(() => { if (biometrics) scan(); }, [biometrics, scan]);
  /** Without the PIN the way back in is the account itself. */
  const signOut = async () => {
    await turnOff();
    client.clear();
    useSession.getState().save(null);
    router.replace('/login');
  };
  return (
    <PinStep
      title={t('pin.enter')} top={<View style={{ marginTop: 44, marginBottom: 14 }}><BrandMark /></View>}
      extraKey={biometrics ? <Tap onPress={scan} label={t('pin.useFingerprint')} style={{ width: '100%', minHeight: 46, flexGrow: 1, alignItems: 'center', justifyContent: 'center' }}><Icon name="fingerprint" size={34} stroke={1.5} /></Tap> : undefined}
      footer={<LinkBtn title={t('pin.forgot')} onPress={() => void signOut()} />}
      check={async (pin) => {
        if (await isPin(pin)) { setTimeout(() => void tryPin(pin), 480); return null; }
        await tryPin(pin);
        const left = useLock.getState().triesLeft;
        if (left > 0) return left === LOCK_TRIES ? t('pin.wrong') : t('pin.left', { n: left });
        await signOut();
        toast(t('pin.outOfTries'), { long: true });
        return t('pin.outOfTries');
      }}
    />
  );
}

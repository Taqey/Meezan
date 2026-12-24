import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { hasBiometrics } from '@/lib/lock/hasBiometrics';
import { useLockAsked } from '@/lib/lock/lockAskedStore';
import { useLock } from '@/lib/lock/lockStore';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { PinStep } from '../components/PinStep';

type Intent = 'first' | 'on' | 'change' | 'off';

/** Choosing, changing or removing the PIN. Changing and removing ask for the current one first. A new PIN is typed twice, then the fingerprint is offered. */
export function PinScreen() {
  const { t } = useLocale();
  const { intent = 'first' } = useLocalSearchParams<{ intent?: Intent }>();
  const lock = useLock();
  const asksCurrent = intent === 'change' || intent === 'off';
  const [step, setStep] = useState<'current' | 'choose' | 'again'>(asksCurrent ? 'current' : 'choose');
  const [chosen, setChosen] = useState('');
  const first = intent === 'first';
  const later = () => { useLockAsked.getState().done(); router.replace('/two-factor-offer'); };
  const soon = (work: () => void) => { setTimeout(work, 480); return null; };

  if (step === 'current') {
    return (
      <PinStep
        key="current" title={t('pin.current')} note={t('pin.currentNote')} onBack={goBack}
        check={async (pin) => {
          if (!(await lock.isPin(pin))) return t('pin.wrong');
          if (intent !== 'off') return soon(() => setStep('choose'));
          await lock.turnOff();
          return soon(() => { goBack(); toast(t('security.lockOff')); });
        }}
      />
    );
  }
  if (step === 'choose') {
    return <PinStep key="choose" title={t('pin.choose')} note={t('pin.chooseNote')} onBack={first ? undefined : goBack} end={first ? <LinkBtn testID="later" title={t('common.later')} onPress={later} /> : undefined} check={async (pin) => { setChosen(pin); return soon(() => setStep('again')); }} />;
  }
  return (
    <PinStep
      key="again" title={t('pin.again')} note={t('pin.againNote')} onBack={() => setStep('choose')}
      check={async (pin) => {
        if (pin !== chosen) return t('pin.mismatch');
        await lock.turnOn(pin, intent === 'change' && lock.biometrics);
        const offer = intent !== 'change' && await hasBiometrics();
        return soon(() => {
          useLockAsked.getState().done();
          if (offer) { router.replace(first ? '/lock-offer?first=1' : '/lock-offer'); return; }
          if (first) { router.replace('/two-factor-offer'); return; }
          goBack();
          toast(t(intent === 'change' ? 'security.pinChanged' : 'security.lockOn'));
        });
      }}
    />
  );
}

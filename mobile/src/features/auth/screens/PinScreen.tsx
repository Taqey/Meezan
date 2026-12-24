import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { useLock } from '@/lib/lock/lockStore';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { PinStep } from '../components/PinStep';

type Intent = 'first' | 'on' | 'change' | 'off';

/** Choosing, changing or removing the PIN. Changing and removing ask for the current one first. */
export function PinScreen() {
  const { t } = useLocale();
  const { intent = 'first', biometrics = '0' } = useLocalSearchParams<{ intent?: Intent; biometrics?: string }>();
  const lock = useLock();
  const asksCurrent = intent === 'change' || intent === 'off';
  const [step, setStep] = useState<'current' | 'choose' | 'again'>(asksCurrent ? 'current' : 'choose');
  const [chosen, setChosen] = useState('');
  const useFinger = intent === 'change' ? lock.biometrics : biometrics === '1';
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
    return <PinStep key="choose" title={t('pin.choose')} note={t(useFinger ? 'pin.chooseBackup' : 'pin.chooseNote')} onBack={goBack} check={async (pin) => { setChosen(pin); return soon(() => setStep('again')); }} />;
  }
  return (
    <PinStep
      key="again" title={t('pin.again')} note={t('pin.againNote')} onBack={() => setStep('choose')}
      check={async (pin) => {
        if (pin !== chosen) return t('pin.mismatch');
        await lock.turnOn(pin, useFinger);
        return soon(() => {
          if (intent === 'first') { if (router.canDismiss()) router.dismissAll(); router.replace('/home'); return; }
          goBack();
          toast(t(intent === 'change' ? 'security.pinChanged' : 'security.lockOn'));
        });
      }}
    />
  );
}

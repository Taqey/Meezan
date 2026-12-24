import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import { useState } from 'react';
import type { ReactNode } from 'react';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Txt } from '@/components/ui/Txt';
import { AgeQuestion } from '@/components/questions/AgeQuestion';
import { DependantsCountQuestion } from '@/components/questions/DependantsCountQuestion';
import { GenderQuestion } from '@/components/questions/GenderQuestion';
import { IncomeKindQuestion } from '@/components/questions/IncomeKindQuestion';
import { NameQuestion } from '@/components/questions/NameQuestion';
import { YesNoQuestion } from '@/components/questions/YesNoQuestion';
import { Dots } from '@/components/ui/Dots';
import { useBackButton } from '@/lib/motion/useBackButton';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { useSignOut } from '@/lib/session/useSignOut';
import { useLocale } from '@/providers/useLocale';
import { ConsentStep } from '../components/ConsentStep';
import { ageOf, birthYearOf } from '../hooks/ageOf';

const STEPS = ['name', 'age', 'gender', 'income', 'dependants', 'count', 'secondIncome', 'consent'] as const;
type Step = (typeof STEPS)[number];

/** The answers given on this phone before the account, when all of them are there. */
function fromDraft(): PersonalDetailsDto | null {
  const { firstName, lastName, age, gender, incomeKinds, dependants, hasSecondIncome } = useDraftProfile.getState();
  if (!firstName || !lastName || age === undefined || !gender || !incomeKinds.length || dependants === undefined) return null;
  return { firstName, lastName, birthYear: birthYearOf(age), gender, incomeKinds, dependants, hasSecondIncome };
}

/**
 * An account from the old site, or a new one made with Google, has none of the answers given at registration. The same questions are asked once, then the
 * terms. It stands in place of the page that was asked for, which opens by itself afterwards.
 */
export function CompleteDetailsScreen() {
  const { t } = useLocale();
  const leave = useSignOut();
  const [step, setStep] = useState<Step>(() => (fromDraft() ? 'consent' : 'name'));
  const [d, setDetails] = useState<Partial<PersonalDetailsDto>>(() => fromDraft() ?? {});
  const [leaving, setLeaving] = useState(false);
  const alone = d.dependants === 0;
  const back = () => {
    if (step === 'name') setLeaving(true);
    else setStep(step === 'consent' && alone ? 'dependants' : (STEPS[STEPS.indexOf(step) - 1] ?? 'name'));
  };
  useBackButton(back);
  const go = (change: Partial<PersonalDetailsDto>, next: Step) => { setDetails({ ...d, ...change }); setStep(next); };
  const shared = { onBack: back, middle: <Dots at={STEPS.indexOf(step) + 1} of={STEPS.length} /> };
  const screens: Record<Step, () => ReactNode> = {
    name: () => <NameQuestion {...shared} value={{ firstName: d.firstName ?? '', lastName: d.lastName ?? '' }} onDone={(name) => go(name, 'age')} />,
    age: () => <AgeQuestion {...shared} value={d.birthYear ? ageOf(d.birthYear) : 30} onDone={(age) => go({ birthYear: birthYearOf(age) }, 'gender')} />,
    gender: () => <GenderQuestion {...shared} value={d.gender} onDone={(gender) => go({ gender }, 'income')} />,
    income: () => <IncomeKindQuestion {...shared} value={d.incomeKinds ?? []} onDone={(incomeKinds) => go({ incomeKinds }, 'dependants')} />,
    dependants: () => <YesNoQuestion key="dependants" {...shared} title={t('dependants.title')} note={t('dependants.note')} value={d.dependants === undefined ? undefined : !alone} onDone={(yes) => (yes ? go({ dependants: d.dependants || 1 }, 'count') : go({ dependants: 0, hasSecondIncome: null }, 'consent'))} />,
    count: () => <DependantsCountQuestion {...shared} value={d.dependants ?? 1} onDone={(dependants) => go({ dependants }, 'secondIncome')} />,
    secondIncome: () => <YesNoQuestion key="secondIncome" {...shared} title={t('secondIncome.title')} note={t('secondIncome.note')} no={t('secondIncome.no')} value={d.hasSecondIncome ?? undefined} onDone={(yes) => go({ hasSecondIncome: yes ?? null }, 'consent')} />,
    consent: () => <ConsentStep {...shared} details={d as PersonalDetailsDto} />,
  };
  return (
    <>
      {screens[step]()}
      <BottomSheet open={leaving} onClose={() => setLeaving(false)} title={t('complete.leave')} bare footer={<><Btn testID="stay" title={t('complete.stay')} onPress={() => setLeaving(false)} /><Btn kind="second" testID="leave" title={t('profile.signOut')} onPress={() => { setLeaving(false); leave(); }} /></>}>
        <Txt>{t('complete.leaveNote')}</Txt>
      </BottomSheet>
    </>
  );
}

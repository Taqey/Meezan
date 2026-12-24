import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import { useState } from 'react';
import { DependantsCountQuestion } from '@/components/questions/DependantsCountQuestion';
import { YesNoQuestion } from '@/components/questions/YesNoQuestion';
import type { BtnPhase } from '@/components/ui/Btn';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

interface DependantsEditProps {
  details: PersonalDetailsDto;
  phase: BtnPhase;
  onDone(change: Pick<PersonalDetailsDto, 'dependants' | 'hasSecondIncome'>): void;
}

/** "Do you support anyone?", then only if yes how many, then whether there is another income. */
export function DependantsEdit({ details, phase, onDone }: DependantsEditProps) {
  const { t } = useLocale();
  const [step, setStep] = useState<'any' | 'count' | 'income'>('any');
  const [dependants, setDependants] = useState(details.dependants);
  if (step === 'count') return <DependantsCountQuestion key="count" value={dependants} onBack={() => setStep('any')} onDone={(value) => { setDependants(value); setStep('income'); }} />;
  if (step === 'income') return <YesNoQuestion key="income" title={t('secondIncome.title')} note={t('secondIncome.note')} no={t('secondIncome.no')} phase={phase} value={details.hasSecondIncome ?? undefined} onBack={() => setStep('count')} onDone={(other) => onDone({ dependants, hasSecondIncome: other ?? null })} />;
  return <YesNoQuestion key="any" title={t('dependants.title')} note={t('dependants.note')} phase={phase} value={dependants > 0} onBack={goBack} onDone={(yes) => { if (yes) setStep('count'); else onDone({ dependants: 0, hasSecondIncome: null }); }} />;
}

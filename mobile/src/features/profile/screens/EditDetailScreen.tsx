import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import { useLocalSearchParams } from 'expo-router';
import { AgeQuestion } from '@/components/questions/AgeQuestion';
import { GenderQuestion } from '@/components/questions/GenderQuestion';
import { IncomeKindQuestion } from '@/components/questions/IncomeKindQuestion';
import { NameQuestion } from '@/components/questions/NameQuestion';
import { Header } from '@/components/ui/Header';
import { Load } from '@/components/ui/Load';
import { Screen } from '@/components/ui/Screen';
import { goBack } from '@/lib/nav/goBack';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';
import { DependantsEdit } from '../components/DependantsEdit';
import { ageOf, birthYearOf } from '../hooks/ageOf';
import { useSaveDetails } from '../hooks/useSaveDetails';

type Part = 'name' | 'age' | 'gender' | 'income' | 'dependants';

/** The registration questions again, one at a time, with the current answer in place. */
export function EditDetailScreen() {
  const { part } = useLocalSearchParams<{ part: Part }>();
  const account = useAccount();
  if (!account.data?.details) return <Screen header={<Header onBack={goBack} />}><Load query={account}>{() => null}</Load></Screen>;
  return <Edit part={part} details={account.data.details} />;
}

function Edit({ part, details }: { part: Part; details: PersonalDetailsDto }) {
  const { t } = useLocale();
  const { phase, save } = useSaveDetails(details);
  const shared = { onBack: goBack, submit: t('common.save'), phase };
  switch (part) {
    case 'age': return <AgeQuestion {...shared} value={ageOf(details.birthYear)} onDone={(age) => save({ birthYear: birthYearOf(age) })} />;
    case 'gender': return <GenderQuestion {...shared} value={details.gender} onDone={(gender) => save({ gender })} />;
    case 'income': return <IncomeKindQuestion {...shared} value={details.incomeKinds} onDone={(incomeKinds) => save({ incomeKinds })} />;
    case 'dependants': return <DependantsEdit details={details} phase={phase} onDone={save} />;
    default: return <NameQuestion {...shared} value={details} onDone={save} />;
  }
}

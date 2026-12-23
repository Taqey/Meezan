import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import type { Question } from '@/components/wizard/Question';
import { useLocale } from '@/providers/useLocale';
import { savingsPlaces } from './savingsPlaces';

export function useSavingsQuestions(kind: SavingsKind): () => Question[] {
  const { t } = useLocale();
  const name = t(`savings.kind.${kind}`);
  const rough = kind === 'gold' || kind === 'currency' || kind === 'funds';
  return () => [
    { key: 'amount', kind: 'amount', title: t('savings.askAmount'), note: rough ? t('savings.askAmountNote') : name, quick: [5000, 20000, 50000, 100000] },
    { key: 'place', kind: 'choice', title: t(kind === 'certificate' ? 'savings.askWhen' : 'savings.askWhere'), note: name, options: savingsPlaces[kind].map((value) => ({ value, title: t(`savings.place.${value}`) })) },
  ];
}

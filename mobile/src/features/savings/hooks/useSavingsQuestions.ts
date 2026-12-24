import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import type { Question } from '@/components/wizard/Question';
import { useLocale } from '@/providers/useLocale';
import { savingsPlaces } from './savingsPlaces';

const AMOUNTS: Record<SavingsKind, readonly number[]> = {
  cash: [2000, 5000, 10000, 25000], certificate: [10000, 50000, 100000, 200000], gold: [6000, 25000, 50000, 100000], funds: [1000, 5000, 20000, 50000], currency: [5000, 10000, 25000, 50000],
};

export function useSavingsQuestions(kind: SavingsKind): () => Question[] {
  const { t } = useLocale();
  const name = t(`savings.kind.${kind}`);
  const rough = kind === 'gold' || kind === 'currency' || kind === 'funds';
  return () => [
    { key: 'amount', kind: 'amount', title: t('savings.askAmount'), note: rough ? t('savings.askAmountNote') : name, quick: AMOUNTS[kind] },
    { key: 'place', kind: 'choice', title: t(kind === 'certificate' ? 'savings.askWhen' : 'savings.askWhere'), note: name, options: savingsPlaces[kind].map((value) => ({ value, title: t(`savings.place.${value}`) })) },
  ];
}

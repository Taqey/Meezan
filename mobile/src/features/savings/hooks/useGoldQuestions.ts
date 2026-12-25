import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import { usePriceTime } from '@/lib/dates/usePriceTime';
import { useAssumptions } from '@/lib/queries/useAssumptions';
import { useLocale } from '@/providers/useLocale';
import { isWeighed } from './goldAnswers';
import { savingsPlaces } from './savingsPlaces';

/** What it is, its karat and weight, and for jewellery whether it is worn. The amount is asked only when the weight is not known. */
export function useGoldQuestions(alreadyWeighed = false): (answers: Answers) => Question[] {
  const { t } = useLocale();
  const when = usePriceTime();
  const { goldBuy21, goldOn, goldAt } = useAssumptions().data ?? {};
  const canWeigh = goldBuy21 !== undefined || alreadyWeighed;
  const name = t('savings.kind.gold');
  const priced = goldOn ? t('gold.pricedAt', { time: when(goldOn, goldAt) }) : name;
  const karats = (place: Answers['place']) => (place === 'jewellery' ? [21, 18, 24, 22, 14] : [24, 21, 22, 18, 14]);
  return (a) => [
    { key: 'place', kind: 'choice', title: t('gold.askKind'), note: name, options: savingsPlaces.gold.map((value) => ({ value, title: t(`savings.place.${value}`) })) },
    ...(a.place !== undefined && a.place !== 'goldFund' && canWeigh ? [{
      key: 'karat', kind: 'choice', title: t('gold.askKarat'), note: priced,
      options: [...(a.place === 'bars' ? [{ value: 'pound', title: t('gold.poundOption') }] : []), ...karats(a.place).map((k) => ({ value: k, title: t('gold.karat', { n: k }) })), { value: 'amount', title: t('gold.unknownWeight') }],
    } as const] : []),
    ...(a.karat === 'pound' && isWeighed(a) ? [{ key: 'pounds', kind: 'slider', title: t('gold.askCount'), min: 0.25, max: 50, step: 0.25, unit: t('gold.unitPounds') } as const]
      : isWeighed(a) ? [{ key: 'grams', kind: 'weight', title: t('gold.askWeight'), note: t('gold.askWeightNote'), unit: t('gold.unitGrams'), quick: a.place === 'jewellery' ? [3, 5, 10, 20] : [5, 10, 20, 50] } as const]
        : [{ key: 'amount', kind: 'amount', title: t('savings.askAmount'), note: t('savings.askAmountNote'), quick: [6000, 25000, 50000, 100000] } as const]),
    ...(a.place === 'jewellery' ? [{ key: 'worn', kind: 'choice', title: t('gold.askWorn'), note: t('gold.askWornNote'), options: [{ value: 'yes', title: t('gold.worn'), note: t('gold.wornNote') }, { value: 'no', title: t('gold.kept'), note: t('gold.keptNote') }] } as const] : []),
  ];
}

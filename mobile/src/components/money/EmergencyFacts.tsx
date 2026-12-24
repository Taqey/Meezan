import type { EmergencyFact } from '@meezan/core/contracts/money/EmergencyFact';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

const KNOWN: readonly EmergencyFact[] = ['underMonth', 'underThird', 'underTwoThirds', 'nearlyFull', 'irregular', 'heavyReserve', 'veryHeavyReserve', 'overHalfReserve', 'costlyDebt', 'tight', 'waitsForMore', 'spent', 'taken'];

/** Why the emergency part is this much: where the percentage starts, then what changed it. */
export function EmergencyFacts({ facts }: { facts: readonly EmergencyFact[] }) {
  const { t } = useLocale();
  // A reason from a newer server is left out instead of showing its code.
  return <>{facts.filter((x) => KNOWN.includes(x)).map((x) => <Txt key={x} style={{ paddingVertical: 6 }}>{t(`emergencyFact.${x}`)}</Txt>)}</>;
}

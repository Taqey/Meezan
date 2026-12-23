import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useShort } from '@/components/ui/useShort';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** The one number home answers with: the money that is really there. */
export function InHand({ amount, reserved, next, onWhy }: { amount: number; reserved: number; next: string; onWhy(): void }) {
  const { t } = useLocale();
  const money = useMoney();
  const short = useShort();
  const over = amount < 0;
  const title = t(over ? 'home.overspent' : 'home.inHand');
  return (
    <>
      <HiddenBanner surface="panelButton" color="onPanel" />
      <Tap onPress={onWhy} ripple={false} scale={0.985} testID="in-hand" label={`${title} ${money(Math.abs(amount))}. ${next}. ${t('common.howComputed')}`} style={{ paddingTop: 8, paddingBottom: 4 }}>
        <Txt size={18} weight="semibold" color="onPanel">{title}</Txt>
        <RollingNumber personal value={Math.round(Math.abs(amount))} size={short ? 76 : 96} color={over ? 'figureDown' : amount === 0 ? 'onPanel' : 'figureUp'} />
        {reserved > 0 && !over ? <Txt color="panelMuted">{t('home.reserved', { amount: money(reserved) })}</Txt> : null}
        <Txt color="panelMuted">{next}</Txt>
        <Txt size={15} weight="semibold" color="onPanel" underline style={{ marginTop: 2 }}>{t('common.howComputed')}</Txt>
      </Tap>
    </>
  );
}

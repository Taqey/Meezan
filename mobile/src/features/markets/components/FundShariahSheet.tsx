import { BottomSheet } from '@/components/ui/BottomSheet';
import { Hint } from '@/components/ui/Hint';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

export function FundShariahSheet({ compliant, open, onClose }: { compliant: boolean; open: boolean; onClose(): void }) {
  const { t } = useLocale();
  return (
    <BottomSheet open={open} onClose={onClose} title={t('stock.shariah')}>
      <Txt size={32} weight="display" color={compliant ? 'positive' : 'text'}>{t(compliant ? 'shariah.compliant' : 'shariah.fund.no')}</Txt>
      <Txt>{t(compliant ? 'shariah.fund.yesText' : 'shariah.fund.noText')}</Txt>
      <Hint text={t('shariah.foot')} />
    </BottomSheet>
  );
}

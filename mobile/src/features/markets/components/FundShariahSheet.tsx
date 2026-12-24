import { BottomSheet } from '@/components/ui/BottomSheet';
import { Hint } from '@/components/ui/Hint';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

/** Only for a compliant fund: the page of a conventional one says nothing about Shariah. */
export function FundShariahSheet({ open, onClose }: { open: boolean; onClose(): void }) {
  const { t } = useLocale();
  return (
    <BottomSheet open={open} onClose={onClose} title={t('stock.shariah')}>
      <Txt size={32} weight="display" color="positive">{t('shariah.compliant')}</Txt>
      <Txt>{t('shariah.fund.yesText')}</Txt>
      <Hint text={t('shariah.foot')} />
    </BottomSheet>
  );
}

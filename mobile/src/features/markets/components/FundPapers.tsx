import type { FundDocumentDto } from '@meezan/core/contracts/market/FundDocumentDto';
import { Linking } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Row } from '@/components/ui/Row';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** The yearly fee and the links to the prospectus. The row stays when there is no link yet, so its place is known. */
export function FundPapers({ fee, papers }: { fee?: number; papers: readonly FundDocumentDto[] }) {
  const { t } = useLocale();
  const open = (url: string) => { Linking.openURL(url).catch(() => toast(t('fund.prospectus.failed'), { long: true })); };
  return (
    <Group style={{ marginTop: 12 }}>
      {fee ? <Row title={t('fund.fee')} value={isolate(formatPercent(fee))} valueColor="text" valueWeight="semibold" /> : null}
      {papers.length ? papers.map((x, i) => <Row key={x.url} testID={`paper-${i}`} title={x.name ?? t('fund.prospectus')} note={t('fund.prospectus.note')} onPress={() => open(x.url)} />) : <Row title={t('fund.prospectus')} value={t('fund.prospectus.none')} />}
    </Group>
  );
}

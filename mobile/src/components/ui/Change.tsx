import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';
import { Txt } from './Txt';

/** A signed percentage: green up, red down, grey flat. */
export function Change({ value, size = 16, digits = 2, align = 'end' }: { value: number | undefined; size?: number; digits?: number; align?: 'start' | 'end' }) {
  const { t } = useLocale();
  if (value === undefined) return <Txt size={size} color="muted">{t('common.notAvailable')}</Txt>;
  return <Txt size={size} weight="semibold" align={align} color={value > 0 ? 'positive' : value < 0 ? 'negative' : 'muted'}>{isolate(formatPercent(value, { sign: true, digits }))}</Txt>;
}

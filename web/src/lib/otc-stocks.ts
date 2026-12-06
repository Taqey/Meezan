export const OTC_TICKERS = new Set<string>([
  'ACRO',
  'ALEX',
  'APPC',
  'DCRC',
  'DIFC',
  'EITP',
  'ESAC',
  'ESRS',
  'GTHE',
  'HCFI',
  'IRAX',
  'MKIT',
  'NBKE',
  'NCGC',
  'PACH',
  'RMTV',
  'SMPP',
  'SNFI',
  'SUCE',
  'TORA',
  'UASG',
  'WATP',
]);

export function normalizeOtcTicker(ticker: string): string {
  return ticker.trim().toUpperCase().replace(/\.CA$/i, '');
}

export function isOtcStock(ticker: string | null | undefined): boolean {
  if (!ticker) return false;
  return OTC_TICKERS.has(normalizeOtcTicker(ticker));
}

export function isOtcTradingDayCairo(date: Date = new Date()): boolean {
  const parts = new Intl.DateTimeFormat('en-US', {
    timeZone: 'Africa/Cairo',
    weekday: 'short',
    hour: '2-digit',
    hourCycle: 'h23',
  }).formatToParts(date);
  const weekday = parts.find((p) => p.type === 'weekday')?.value ?? '';
  const hour = Number(parts.find((p) => p.type === 'hour')?.value ?? '0');

  if (weekday === 'Mon') return hour >= 10;
  if (weekday === 'Tue') return hour < 10;
  if (weekday === 'Wed') return hour >= 10;
  if (weekday === 'Thu') return hour < 10;
  return false;
}

export function resolveEffectiveStockChangePct(
  ticker: string,
  rawChangePct: number | null | undefined,
  date: Date = new Date()
): number | null {
  if (isOtcStock(ticker) && !isOtcTradingDayCairo(date)) {
    return null;
  }
  return rawChangePct ?? null;
}

export type AdminTab = 'ops' | 'stocks' | 'funds' | 'settings' | 'learn';
export type ScraperProvider = 'TradingView' | 'Mubasher' | 'Starta' | 'Auto';

export const SCRAPER_PROVIDERS: ReadonlyArray<{
  id: ScraperProvider;
  label: string;
  hint: string;
}> = [
  { id: 'TradingView', label: 'TradingView (موصى به)', hint: 'سريع ومباشر بدون حظر — يدعم الأسعار وOHLC' },
  { id: 'Mubasher', label: 'مباشر (Mubasher)', hint: 'مباشر للأسهم والمستويات الفنية' },
  { id: 'Starta', label: 'ستارتا (Starta)', hint: 'موقع ستارتا للشركات' },
  { id: 'Auto', label: 'تلقائي (Auto Fallback)', hint: 'TradingView ← Mubasher ← Starta' },
];

export function formatDateTime(iso?: string | null): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return '—';
  return d.toLocaleString('ar-EG', {
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

export function formatSyncStatus(status: number, failed: number, errorSummary?: string | null) {
  if (errorSummary || status === 3) {
    return { label: 'خطأ', cls: 'bg-[var(--bad-soft)] text-[var(--bad)]' };
  }
  if (failed > 0 || status === 2) {
    return { label: 'مكتمل بتحذيرات', cls: 'bg-[var(--warn-soft)] text-[var(--warn)]' };
  }
  if (status === 1) {
    return { label: 'يعمل الآن', cls: 'bg-[var(--accent-soft)] text-[var(--accent)]' };
  }
  return { label: 'سليم', cls: 'bg-[var(--good-soft)] text-[var(--good)]' };
}

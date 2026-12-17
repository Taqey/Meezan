import { describe, expect, it } from 'vitest';
import { formatDateTime, formatSyncStatus, SCRAPER_PROVIDERS } from './admin-utils';

describe('admin-utils', () => {
  it('exposes the 4 scraper providers with TradingView first', () => {
    expect(SCRAPER_PROVIDERS.map((p) => p.id)).toEqual([
      'TradingView',
      'Mubasher',
      'Starta',
      'Auto',
    ]);
  });

  it('formats date strings safely and returns dash for null or invalid', () => {
    expect(formatDateTime(null)).toBe('—');
    expect(formatDateTime(undefined)).toBe('—');
    expect(formatDateTime('not-a-date')).toBe('—');
    expect(formatDateTime('2026-12-16T10:30:00Z')).not.toBe('—');
  });

  it('classifies sync status into error, warning, running, or healthy', () => {
    expect(formatSyncStatus(3, 0, null).label).toBe('خطأ');
    expect(formatSyncStatus(0, 0, 'timeout').label).toBe('خطأ');
    expect(formatSyncStatus(0, 2, null).label).toBe('مكتمل بتحذيرات');
    expect(formatSyncStatus(2, 0, null).label).toBe('مكتمل بتحذيرات');
    expect(formatSyncStatus(1, 0, null).label).toBe('يعمل الآن');
    expect(formatSyncStatus(0, 0, null).label).toBe('سليم');
  });
});

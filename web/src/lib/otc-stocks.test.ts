import { describe, expect, it } from 'vitest';
import {
  isOtcStock,
  isOtcTradingDayCairo,
  normalizeOtcTicker,
  resolveEffectiveStockChangePct,
} from './otc-stocks';

describe('otc-stocks', () => {
  it('recognizes OTC tickers including .CA suffix and lowercase', () => {
    expect(normalizeOtcTicker('irax.ca')).toBe('IRAX');
    expect(isOtcStock('DCRC')).toBe(true);
    expect(isOtcStock('pach.ca')).toBe(true);
    expect(isOtcStock('COMI')).toBe(false);
    expect(isOtcStock(null)).toBe(false);
  });

  it('treats only active/latest Mon & Wed EGX sessions (10:00 Cairo open) as OTC trading days', () => {
    // Monday 01:07 AM Cairo -> pre-market, latest session is Sunday -> false
    expect(isOtcTradingDayCairo(new Date('2026-12-07T01:07:00+02:00'))).toBe(false);
    // Monday 10:30 AM Cairo -> Monday session active -> true
    expect(isOtcTradingDayCairo(new Date('2026-12-07T10:30:00+02:00'))).toBe(true);
    // Tuesday 09:00 AM Cairo -> latest session is still Monday -> true
    expect(isOtcTradingDayCairo(new Date('2026-12-08T09:00:00+02:00'))).toBe(true);
    // Tuesday 11:00 AM Cairo -> Tuesday session active (not Mon/Wed) -> false
    expect(isOtcTradingDayCairo(new Date('2026-12-08T11:00:00+02:00'))).toBe(false);
    // Wednesday 09:00 AM Cairo -> latest session is still Tuesday -> false
    expect(isOtcTradingDayCairo(new Date('2026-12-09T09:00:00+02:00'))).toBe(false);
    // Wednesday 11:00 AM Cairo -> Wednesday session active -> true
    expect(isOtcTradingDayCairo(new Date('2026-12-09T11:00:00+02:00'))).toBe(true);
    // Thursday 09:00 AM Cairo -> latest session is still Wednesday -> true
    expect(isOtcTradingDayCairo(new Date('2026-12-10T09:00:00+02:00'))).toBe(true);
    // Thursday 11:00 AM Cairo -> Thursday session active -> false
    expect(isOtcTradingDayCairo(new Date('2026-12-10T11:00:00+02:00'))).toBe(false);
    // Sunday, Friday, Saturday -> false
    expect(isOtcTradingDayCairo(new Date('2026-12-06T12:00:00+02:00'))).toBe(false);
    expect(isOtcTradingDayCairo(new Date('2026-12-11T12:00:00+02:00'))).toBe(false);
    expect(isOtcTradingDayCairo(new Date('2026-12-12T12:00:00+02:00'))).toBe(false);
  });

  it('returns null changePct for OTC stocks on non-Mon/Wed sessions and preserves it on Mon/Wed or regular stocks', () => {
    const mondayPreMarket = new Date('2026-12-07T01:07:00+02:00');
    const mondaySession = new Date('2026-12-07T12:00:00+02:00');

    expect(resolveEffectiveStockChangePct('DCRC', 19.54, mondayPreMarket)).toBeNull();
    expect(resolveEffectiveStockChangePct('DCRC', 19.54, mondaySession)).toBe(19.54);
    expect(resolveEffectiveStockChangePct('COMI', -0.4, mondayPreMarket)).toBe(-0.4);
  });
});

import { describe, expect, it } from 'vitest';
import { computeClassicPivot, statusLabelAr } from './stock-pivot';

describe('stock-pivot helpers', () => {
  it('computes classic pivot, R1/R2, and clamped S1/S2', () => {
    const res = computeClassicPivot(120, 90, 105);
    expect(res.pivot).toBe(105);
    expect(res.resistance1).toBe(120);
    expect(res.support1).toBe(90);
    expect(res.resistance2).toBe(135);
    expect(res.support2).toBe(75);
    expect(res.isCalculatedFallback).toBe(true);
  });

  it('clamps negative support levels to 0.01', () => {
    const res = computeClassicPivot(100, 10, 20);
    expect(res.support1).toBe(0.01);
    expect(res.support2).toBe(0.01);
  });

  it('maps shariah status strings to Arabic labels and tones', () => {
    expect(statusLabelAr('Compliant')).toEqual({ text: 'متوافق', tone: 'good' });
    expect(statusLabelAr('non-compliant')).toEqual({ text: 'غير متوافق', tone: 'bad' });
    expect(statusLabelAr('Doubtful')).toEqual({ text: 'مختلط / مراجعة', tone: 'warn' });
    expect(statusLabelAr(null)).toEqual({ text: 'غير متاح', tone: 'muted' });
  });
});

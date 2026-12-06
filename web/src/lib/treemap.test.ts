import { describe, expect, it } from 'vitest';
import { computeTreemapLayout, getHeatmapStyle, type TreemapItem } from './treemap';

describe('computeTreemapLayout', () => {
  it('returns empty array for empty input', () => {
    expect(computeTreemapLayout([])).toEqual([]);
  });

  it('fills 100%x100% for a single item', () => {
    const rects = computeTreemapLayout([{ id: 'a', label: 'A', value: 42 }]);
    expect(rects).toHaveLength(1);
    expect(rects[0].x).toBeCloseTo(0, 5);
    expect(rects[0].y).toBeCloseTo(0, 5);
    expect(rects[0].w).toBeCloseTo(100, 5);
    expect(rects[0].h).toBeCloseTo(100, 5);
  });

  it('produces non-overlapping rects inside [0, 100] whose total area equals 10000', () => {
    const items: TreemapItem[] = [
      { id: '1', label: 'بنوك', value: 30, changePct: 2.1 },
      { id: '2', label: 'عقارات', value: 24, changePct: -1.4 },
      { id: '3', label: 'اتصالات', value: 16, changePct: 0.4 },
      { id: '4', label: 'صناعة', value: 12, changePct: 3.5 },
      { id: '5', label: 'رعاية', value: 9, changePct: -3.2 },
      { id: '6', label: 'سياحة', value: 5, changePct: 0 },
      { id: '7', label: 'نقل', value: 4, changePct: -0.2 },
    ];
    const rects = computeTreemapLayout(items);
    expect(rects).toHaveLength(items.length);

    let areaSum = 0;
    for (const r of rects) {
      expect(r.x).toBeGreaterThanOrEqual(-1e-6);
      expect(r.y).toBeGreaterThanOrEqual(-1e-6);
      expect(r.x + r.w).toBeLessThanOrEqual(100 + 1e-6);
      expect(r.y + r.h).toBeLessThanOrEqual(100 + 1e-6);
      expect(r.w).toBeGreaterThan(0);
      expect(r.h).toBeGreaterThan(0);
      areaSum += r.w * r.h;
    }
    expect(areaSum).toBeCloseTo(10000, 2);

    // Check pairwise non-overlap
    for (let i = 0; i < rects.length; i++) {
      for (let j = i + 1; j < rects.length; j++) {
        const a = rects[i];
        const b = rects[j];
        const overlapX = Math.min(a.x + a.w, b.x + b.w) - Math.max(a.x, b.x);
        const overlapY = Math.min(a.y + a.h, b.y + b.h) - Math.max(a.y, b.y);
        expect(overlapX <= 1e-5 || overlapY <= 1e-5).toBe(true);
      }
    }
  });

  it('normalizes zero or negative values without dropping items', () => {
    const rects = computeTreemapLayout([
      { id: 'a', label: 'A', value: 0 },
      { id: 'b', label: 'B', value: -5 },
      { id: 'c', label: 'C', value: 10 },
    ]);
    expect(rects).toHaveLength(3);
    for (const r of rects) {
      expect(r.w * r.h).toBeGreaterThan(0);
    }
  });
});

describe('getHeatmapStyle', () => {
  it('maps positive, negative, and neutral change percentages to distinct high-contrast bands', () => {
    expect(getHeatmapStyle(4.2).bg).toBe('#047857');
    expect(getHeatmapStyle(1.1).bg).toBe('#059669');
    expect(getHeatmapStyle(0.2).bg).toBe('#0f766e');
    expect(getHeatmapStyle(0).bg).toBe('#334155');
    expect(getHeatmapStyle(null).bg).toBe('#334155');
    expect(getHeatmapStyle(-1.2).bg).toBe('#dc2626');
    expect(getHeatmapStyle(-4.5).bg).toBe('#991b1b');
  });
});

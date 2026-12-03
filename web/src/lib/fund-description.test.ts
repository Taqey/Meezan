import { describe, expect, it } from 'vitest';
import {
  filterPriceHistoryByRange,
  matchStartaFund,
  parseFundDescription,
  type StartaFundSnapshot,
} from './fund-description';

describe('Fund Description Parser & NAV Range Filter (TDD)', () => {
  it('extracts structured allocations and intro paragraphs from Pharos-style description', () => {
    const desc = `صندوق أسهم مباشر للاستثمار في الأسهم المصرية.

حدود التوزيع الاستثماري:
- الأسهم وشهادات الإيداع الدولية: ≥ 50% و≤ 95% من صافي قيمة أصول الصندوق، مع إمكانية النزول عن الحد الأدنى.
- الودائع وأدوات الدخل الثابت: ≤ 100% من صافي أصول الصندوق.
- السيولة: ≥ 5% من صافي أصول الصندوق.
- سندات الشركات والصكوك: ≤ 40% من إجمالي استثمارات الصندوق، بشرط ألا يقل التصنيف الائتماني عن (-BBB).`;

    const parsed = parseFundDescription(desc);
    expect(parsed.introParagraphs).toHaveLength(1);
    expect(parsed.allocations).toHaveLength(4);
    expect(parsed.allocations[0]).toMatchObject({
      label: 'الأسهم وشهادات الإيداع الدولية',
      minPct: 50,
      maxPct: 95,
    });
    expect(parsed.allocations[1].maxPct).toBe(100);
    expect(parsed.allocations[2].maxPct).toBe(5);
    expect(parsed.allocations[3].maxPct).toBe(40);
  });

  it('filters NAV history across 1W, 1M, 3M, 6M, YTD, 1Y, 3Y, 5Y and computes period return', () => {
    const pts = [
      { date: '2022-01-01', price: 100 },
      { date: '2025-01-05', price: 200 },
      { date: '2026-06-01', price: 250 },
      { date: '2026-11-01', price: 290 },
      { date: '2026-12-01', price: 300 },
    ];

    const r5y = filterPriceHistoryByRange(pts, '5Y');
    expect(r5y.points).toHaveLength(5);
    expect(r5y.periodReturnPct).toBe(200);

    const r1m = filterPriceHistoryByRange(pts, '1M');
    expect(r1m.points).toHaveLength(2);
    expect(r1m.periodReturnPct).toBeCloseTo(3.45, 2);
  });

  it('matches Starta Markets fund snapshots by slug or normalized Arabic name', () => {
    const startaList: StartaFundSnapshot[] = [
      {
        slug: '2738-abc-bank-egypt-fund',
        nameAr: 'صندوق بنك ABC مصر',
        altNameAr: 'صندوق استثمار بنك المؤسسة العربية المصرفية - مصر',
        nameEn: 'Bank ABC Egypt Fund',
        latestNav: 558.94,
        return1Y: 44.32,
      },
      {
        slug: '101-pharos-first-fund',
        nameAr: 'صندوق فاروس الأول',
        altNameAr: 'صندوق استثمار فاروس الأول',
        nameEn: 'Pharos First Fund',
        latestNav: 412.5,
        return1Y: 60.12,
      },
    ];

    expect(matchStartaFund({ slug: '2738-abc-bank-egypt-fund' }, startaList)?.latestNav).toBe(558.94);
    expect(matchStartaFund({ nameAr: 'صندوق استثمار فاروس الاول' }, startaList)?.latestNav).toBe(412.5);
    expect(matchStartaFund({ nameAr: 'صندوق غير موجود تماماً' }, startaList)).toBeNull();
  });
});

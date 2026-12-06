import { describe, expect, it } from 'vitest';
import {
  computeAllocationScenarios,
  filterPriceHistoryByRange,
  getUnmatchedStartaFunds,
  inferStartaFundMeta,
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

  it('extracts allocations from symbol-leading lines like Beltone Wafra', () => {
    const desc = `صندوق بلتون ذو العائد التراكمي للاستثمار في أسهم مؤشر الشريعة EGX33.

الهيكل الأساسي للاستثمار
≥ 90% من صافي الأصول أسهم مؤشر EGX33 Shariah
≤ 10% أدوات سيولة واستثمارات متوافقة مع الشريعة`;

    const parsed = parseFundDescription(desc);
    expect(parsed.allocations).toHaveLength(2);
    expect(parsed.allocations[0]).toMatchObject({
      label: 'أسهم مؤشر EGX33 Shariah',
      maxPct: 90,
      operator: 'gte',
    });
    expect(parsed.allocations[1]).toMatchObject({
      label: 'أدوات سيولة واستثمارات متوافقة مع الشريعة',
      maxPct: 10,
      operator: 'lte',
    });

    const scenarios = computeAllocationScenarios(parsed.allocations, desc);
    expect(scenarios.isFlexible).toBe(true);
    expect(scenarios.normal.map((s) => s.pct)).toEqual([100, 0]);
    expect(scenarios.defensive.map((s) => s.pct)).toEqual([90, 10]);
  });

  it('extracts allocations from numbered parenthetical lines', () => {
    const desc = `1- الاستثمار في الأسهم المدرجة (حتى 90% كحد أقصى)
3- الاستثمار في صناديق أخرى متوافقة مع الشريعة (بحد أقصى 20%)`;

    const parsed = parseFundDescription(desc);
    expect(parsed.allocations).toHaveLength(2);
    expect(parsed.allocations[0]).toMatchObject({
      label: 'الاستثمار في الأسهم المدرجة',
      maxPct: 90,
      operator: 'lte',
    });
    expect(parsed.allocations[1]).toMatchObject({
      label: 'الاستثمار في صناديق أخرى متوافقة مع الشريعة',
      maxPct: 20,
      operator: 'lte',
    });
  });

  it('extracts asset-class allocations from prose fallback while ignoring single-company caps', () => {
    const desc = `يعتمد الصندوق على توجيه النسبة الأكبر من أصوله إلى أسهم الشركات الصناعية حيث لا تقل قيمتها عن 90% من إجمالي الأصول في أي وقت، فيما لا تتجاوز نسبة السيولة النقدية 10% من الأصول. ولا يجوز للصندوق الاستثمار في أوراق مالية لشركة واحدة بما يزيد عن 20% من أصول الصندوق.`;

    const parsed = parseFundDescription(desc);
    expect(parsed.allocations).toHaveLength(2);
    expect(parsed.allocations[0]).toMatchObject({
      label: 'الأسهم المقيدة',
      maxPct: 90,
      operator: 'gte',
    });
    expect(parsed.allocations[1]).toMatchObject({
      label: 'السيولة والودائع البنكية',
      maxPct: 10,
      operator: 'lte',
    });
  });

  it('extracts all 3 allocations and builds 100% normal & defensive scenarios for CI Capital flexible funds', () => {
    const desc = `تعتمد السياسة الاستثمارية للصندوق على توجيه الجزء الأكبر من الأصول إلى الأسهم المقيدة بالبورصة المصرية في قطاعه المستهدف، بحد أقصى 95% من إجمالي أموال الإصدار، مع إمكانية تخفيض هذه النسبة وفقاً لرؤية مدير الاستثمار. كما يمكن استثمار ما يصل إلى 60% في أدوات الدين الحكومية مثل أذون وسندات الخزانة، إلى جانب الاحتفاظ بنسبة لا تتجاوز 10% من السيولة في حسابات جارية أو ودائع لدى البنوك الخاضعة لإشراف البنك المركزي المصري.`;

    const parsed = parseFundDescription(desc);
    expect(parsed.allocations).toHaveLength(3);
    expect(parsed.allocations[0]).toMatchObject({ label: 'أسهم القطاع المستهدف', maxPct: 95 });
    expect(parsed.allocations[1]).toMatchObject({ label: 'أدوات الدين الحكومية', maxPct: 60 });
    expect(parsed.allocations[2]).toMatchObject({ label: 'السيولة والودائع البنكية', maxPct: 10 });

    const scenarios = computeAllocationScenarios(parsed.allocations, desc);
    expect(scenarios.isFlexible).toBe(true);
    expect(scenarios.normal.reduce((s, x) => s + x.pct, 0)).toBe(100);
    expect(scenarios.normal.map((s) => s.pct)).toEqual([95, 5]);
    expect(scenarios.normal[1].mergedDetails).toHaveLength(2);
    expect(scenarios.defensive.reduce((s, x) => s + x.pct, 0)).toBe(100);
    expect(scenarios.defensive.map((s) => s.pct)).toEqual([30, 60, 10]);
  });

  it('uses official curated prospectus for pharos-fund-1 (95% max equity, 70% max money-market/fixed-income, 5% min cash)', () => {
    const parsed = parseFundDescription('صندوق أسهم مفتوح.', 'pharos-fund-1');
    expect(parsed.allocations).toHaveLength(3);
    expect(parsed.otherBullets).toHaveLength(3);

    const scenarios = computeAllocationScenarios(parsed.allocations);
    expect(scenarios.isFlexible).toBe(true);
    expect(scenarios.normal.map((s) => s.pct)).toEqual([95, 0, 5]);
    expect(scenarios.defensive.map((s) => s.pct)).toEqual([0, 70, 30]);
  });

  it('models Mubasher Equity Fund (50-95% equity, <=100% fixed income, >=5% cash) cleanly', () => {
    const desc = `لا تزيد نسبة ما يستثمر الصندوق في الأسهم المصرية وشهادات الإيداع الدولية عن 95% من صافي أصوله، مع حد أدنى يصل إلى 50% وفقاً لرؤية مدير الاستثمار وظروف السوق. و يمكن استثمار ما يصل إلى 100% من أصول الصندوق في الودائع وأدوات الدخل الثابت والحكومية لمواجهة مخاطر السوق. و لا تقل السيولة عن 5% من صافي أصول الصندوق في جميع الأوقات.`;

    const parsed = parseFundDescription(desc);
    expect(parsed.allocations).toHaveLength(3);

    const scenarios = computeAllocationScenarios(parsed.allocations, desc);
    expect(scenarios.isFlexible).toBe(true);
    expect(scenarios.normal.map((s) => s.pct)).toEqual([95, 0, 5]);
    expect(scenarios.defensive.map((s) => s.pct)).toEqual([50, 45, 5]);

    const curatedMubasher = parseFundDescription('صندوق استثماري يركز على الأسهم المصرية لتحقيق عائد متوازن.', 'mubasher-equity-fund');
    expect(curatedMubasher.allocations).toHaveLength(3);
    expect(curatedMubasher.introParagraphs).toHaveLength(3);
    const curatedScenarios = computeAllocationScenarios(curatedMubasher.allocations);
    expect(curatedScenarios.normal.map((s) => s.pct)).toEqual([95, 0, 5]);
    expect(curatedScenarios.defensive.map((s) => s.pct)).toEqual([50, 45, 5]);
  });

  it('models Sahmy 70 NI Capital (>=90% equity, <=10% cash) cleanly', () => {
    const desc = `يستثمر الصندوق ما لا يقل عن 90% من صافي أصوله في الأسهم المكونة له، مع تخصيص نسبة لا تتجاوز 10% في صورة سيولة أو أدوات نقدية.`;

    const parsed = parseFundDescription(desc);
    expect(parsed.allocations).toHaveLength(2);

    const scenarios = computeAllocationScenarios(parsed.allocations, desc);
    expect(scenarios.isFlexible).toBe(true);
    expect(scenarios.normal.map((s) => s.pct)).toEqual([100, 0]);
    expect(scenarios.defensive.map((s) => s.pct)).toEqual([90, 10]);
  });

  it('produces valid 100% normal and defensive scenarios for all 7 newly curated funds', () => {
    const slugs = [
      'beltone-meya-100',
      'al-raeed-fund-pioneers',
      'ci-financial-fintech-sectoral-fund-cff',
      'alpha-shariaa-fund-kfh-bank',
      'ci-real-estate-fund-cre',
      'beltone-real-estate-fund',
      'sanabel-islamic-fund',
    ];

    for (const slug of slugs) {
      const parsed = parseFundDescription('وصف مختصر', slug);
      expect(parsed.allocations.length).toBeGreaterThanOrEqual(2);
      const scenarios = computeAllocationScenarios(parsed.allocations);
      expect(scenarios.isFlexible).toBe(true);
      expect(scenarios.normal.reduce((sum, x) => sum + x.pct, 0)).toBe(100);
      expect(scenarios.defensive.reduce((sum, x) => sum + x.pct, 0)).toBe(100);
    }
  });

  it('models Sahmy NI Capital (40-95% equity, <=60% T-bills/deposits, <=30% corporate sukuk) and avoids fake sub-cap ranges', () => {
    const curated = parseFundDescription('وصف الصندوق', 'sahmy-fund-ni-capital');
    expect(curated.allocations).toHaveLength(3);

    const scenarios = computeAllocationScenarios(curated.allocations);
    expect(scenarios.isFlexible).toBe(true);
    expect(scenarios.normal.map((s) => s.pct)).toEqual([95, 5]);
    expect(scenarios.normal[1].mergedDetails).toHaveLength(2);
    expect(scenarios.defensive.map((s) => s.pct)).toEqual([40, 60]);
    expect(scenarios.defensive[1].mergedDetails).toHaveLength(2);

    const genericProse = `يجوز الاستثمار في سندات الشركات وصكوك التوريق القابلة للتداول بحد أقصى 30% من أموال الصندوق، على ألا يتجاوز الاستثمار في أي إصدار واحد 20% من قيمة الإصدار.`;
    const parsedProse = parseFundDescription(genericProse);
    expect(parsedProse.allocations).toHaveLength(1);
    expect(parsedProse.allocations[0].minPct).toBeUndefined();
    expect(parsedProse.allocations[0].maxPct).toBe(30);
    expect(parsedProse.allocations[0].operator).toBe('lte');
  });

  it('returns unmatched Starta-only funds and infers Shariah/type metadata', () => {
    const apiFunds = [{ slug: '2738-abc-bank-egypt-fund', nameAr: 'صندوق بنك ABC مصر' }];
    const startaList: StartaFundSnapshot[] = [
      { slug: '2738-abc-bank-egypt-fund', nameAr: 'صندوق بنك ABC مصر', latestNav: null },
      { slug: '5959-azimut-fixed-income-fund-az-valu', nameAr: 'صندوق أزيموت فاليو AZ', latestNav: null },
      { slug: '5750-ataa-charitable-investment-fund', nameAr: 'صندوق عطاء الخيري', latestNav: null },
    ];
    const unmatched = getUnmatchedStartaFunds(apiFunds, startaList);
    expect(unmatched).toHaveLength(2);
    expect(inferStartaFundMeta(unmatched[0])).toEqual({ isIslamic: false, typeNameAr: 'صندوق دخل ثابت' });
    expect(inferStartaFundMeta(unmatched[1])).toEqual({ isIslamic: false, typeNameAr: 'صندوق خيري' });
  });
});

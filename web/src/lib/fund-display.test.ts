import { describe, expect, it } from 'vitest';
import meta from '../data/fund-display-meta.json';
import {
  buildFundCategoryTree,
  buildFundTypeStats,
  classifyFundCategoryPath,
  classifyFundType,
  getBankFilterOptions,
  getFundCategoryLabel,
  getManagerFilterOptions,
  isDroppedStartaDuplicate,
  matchesBankFilter,
  matchesEntityFilter,
  matchesFundCategoryIds,
  matchesFundTypes,
  resolveFundBankIds,
  resolveFundBankLabel,
  resolveFundLogo,
  resolveFundReturn,
  resolveFundShortName,
  resolveFundYtdReturn,
  selectSimilarFunds,
} from './fund-display';

describe('fund-display metadata integrity', () => {
  it('contains 206 funds with no parentheses in shortName and local /logos/ paths when present', () => {
    const entries = Object.entries(meta.funds);
    expect(entries.length).toBe(206);
    for (const [slug, item] of entries) {
      expect(item.shortName, slug).not.toMatch(/[()]/);
      if (item.logoPath !== null) {
        expect(item.logoPath, slug).toMatch(/^\/logos\/(banks|managers)\/.+\.png$/);
      }
    }
  });
});

describe('resolveFundShortName', () => {
  it('returns the approved shortName for known slugs', () => {
    expect(resolveFundShortName({ slug: 'bashayer-islamic-fund', displayName: 'old' })).toBe(
      'صندوق البنك الأهلي وبنك البركة السادس بشائر'
    );
    expect(resolveFundShortName({ slug: 'dahab-mubasher-gold-fund', nameAr: 'old' })).toBe(
      'صندوق مباشر للذهب'
    );
    expect(resolveFundShortName({ slug: 'kenz-egx33-shariah-fund', nameAr: 'old' })).toBe(
      'صندوق كنز شريعة'
    );
  });

  it('falls back to displayName then nameAr for unknown slugs', () => {
    expect(resolveFundShortName({ slug: 'unknown-slug', displayName: 'عرض', nameAr: 'أصلي' })).toBe('عرض');
    expect(resolveFundShortName({ slug: 'unknown-slug', nameAr: 'أصلي' })).toBe('أصلي');
    expect(resolveFundShortName({})).toBe('');
  });
});

describe('resolveFundLogo', () => {
  it('resolves dual-bank, kenz, single-bank, and manager logos locally', () => {
    expect(resolveFundLogo({ slug: 'bashayer-islamic-fund', logoUrl: 'https://x.supabase.co/a.png' })).toBe(
      '/logos/banks/nbe+albaraka.png'
    );
    expect(resolveFundLogo({ slug: 'kenz-egx33-shariah-fund' })).toBe('/logos/banks/kenz.png');
    expect(resolveFundLogo({ slug: 'bank-nxt-money-market-fund' })).toBe('/logos/banks/nxt.png');
    expect(resolveFundLogo({ slug: 'beltone-wafra' })).toBe('/logos/managers/beltone.png');
  });

  it('falls back to manager logo for unknown slugs with a recognized manager name instead of supabase', () => {
    expect(
      resolveFundLogo({
        slug: 'new-beltone-fund',
        assetManagerNameAr: 'بلتون لإدارة صناديق الاستثمار',
        logoUrl: 'https://x.supabase.co/storage/a.png',
      })
    ).toBe('/logos/managers/beltone.png');
  });

  it('returns null when nothing matches and logoUrl is empty', () => {
    expect(
      resolveFundLogo({
        slug: 'totally-unknown',
        assetManagerNameAr: 'شركة غير معروفة',
        logoUrl: null,
      })
    ).toBeNull();
  });
});

describe('bank and entity filtering helpers', () => {
  it('supports multi-bank joint funds in every partner bank filter', () => {
    expect(resolveFundBankIds('bashayer-islamic-fund')).toEqual(['nbe', 'albaraka']);
    expect(resolveFundBankLabel('bashayer-islamic-fund')).toContain('الأهلي');
    expect(matchesBankFilter('bashayer-islamic-fund', 'nbe')).toBe(true);
    expect(matchesBankFilter('bashayer-islamic-fund', 'albaraka')).toBe(true);
    expect(matchesBankFilter('bashayer-islamic-fund', 'cib')).toBe(false);
    expect(matchesBankFilter('bashayer-islamic-fund', '')).toBe(true);
  });

  it('returns bank options with logoPath and positive count', () => {
    const opts = getBankFilterOptions();
    expect(opts.length).toBeGreaterThanOrEqual(25);
    expect(opts.some((o) => o.id === 'kenz' && o.count > 0 && o.logoPath === '/logos/banks/kenz.png')).toBe(true);
    expect(opts.some((o) => o.id === 'nbe' && o.count > 0 && o.logoPath === '/logos/banks/nbe.png')).toBe(true);
  });

  it('returns all 25 asset manager options with logoPath and positive count', () => {
    const managers = getManagerFilterOptions();
    expect(managers.length).toBe(25);
    expect(managers.some((m) => m.id === 'beltone' && m.count > 0 && m.logoPath === '/logos/managers/beltone.png')).toBe(
      true
    );
  });

  it('sorts both banks and managers from largest to smallest fund count', () => {
    const banks = getBankFilterOptions();
    for (let i = 1; i < banks.length; i++) {
      expect(banks[i - 1].count).toBeGreaterThanOrEqual(banks[i].count);
    }
    const managers = getManagerFilterOptions();
    for (let i = 1; i < managers.length; i++) {
      expect(managers[i - 1].count).toBeGreaterThanOrEqual(managers[i].count);
    }
  });

  it('matches both bank and manager selections via matchesEntityFilter', () => {
    expect(matchesEntityFilter({ slug: 'bashayer-islamic-fund' }, null)).toBe(true);
    expect(matchesEntityFilter({ slug: 'bashayer-islamic-fund' }, { kind: 'bank', id: 'nbe' })).toBe(true);
    expect(matchesEntityFilter({ slug: 'bashayer-islamic-fund' }, { kind: 'bank', id: 'albaraka' })).toBe(true);
    expect(matchesEntityFilter({ slug: 'bashayer-islamic-fund' }, { kind: 'bank', id: 'cib' })).toBe(false);
    expect(matchesEntityFilter({ slug: 'bashayer-islamic-fund' }, { kind: 'manager', id: 'al-ahly' })).toBe(true);
    expect(matchesEntityFilter({ slug: 'beltone-wafra' }, { kind: 'manager', id: 'beltone' })).toBe(true);
    expect(matchesEntityFilter({ slug: 'beltone-wafra' }, { kind: 'manager', id: 'azimut' })).toBe(false);
    expect(
      matchesEntityFilter(
        { slug: 'future-new-fund', assetManagerNameAr: 'بلتون لإدارة صناديق الاستثمار' },
        { kind: 'manager', id: 'beltone' }
      )
    ).toBe(true);
  });
});

describe('isDroppedStartaDuplicate', () => {
  it('flags the 23 confirmed duplicate Starta slugs and preserves unique ones', () => {
    expect(isDroppedStartaDuplicate('2728-national-bank-of-egypt-mutual-fund-1')).toBe(true);
    expect(isDroppedStartaDuplicate('5912-gig-egypt-takaful-shariah-money-market-fund-makaseb-2')).toBe(true);
    expect(isDroppedStartaDuplicate('2738-abc-bank-egypt-fund')).toBe(false);
    expect(isDroppedStartaDuplicate(undefined)).toBe(false);
  });
});

describe('resolveFundReturn & resolveFundYtdReturn', () => {
  it('returns strict 1Y in 1Y mode without falling back to returnYtd', () => {
    expect(
      resolveFundReturn({ return1Y: 20.5 }, { return1Y: 21.1, returnYtd: 18.2 }, '1Y')
    ).toBe(21.1);
    expect(
      resolveFundReturn({ return1Y: 20.5 }, { return1Y: null, returnYtd: 18.2 }, '1Y')
    ).toBe(20.5);
    expect(
      resolveFundReturn({ return1Y: null }, { return1Y: null, returnYtd: 18.2 }, '1Y')
    ).toBeNull();
  });

  it('always resolves YTD with 1Y fallback for العام الحالي display and sorting', () => {
    expect(
      resolveFundYtdReturn({ return1Y: 20.5 }, { returnYtd: 18.2, return1Y: 21.1 })
    ).toBe(18.2);
    expect(
      resolveFundYtdReturn({ return1Y: 20.5 }, { returnYtd: null, return1Y: 21.1 })
    ).toBe(21.1);
    expect(resolveFundYtdReturn({ return1Y: 20.5 }, null)).toBe(20.5);
    expect(resolveFundYtdReturn({ return1Y: null }, null)).toBeNull();
  });
});

describe('fund type classification and bar-graph stats', () => {
  it('classifies API and Starta typeNameAr strings into canonical type IDs', () => {
    expect(classifyFundType({ typeNameAr: 'صندوق أسهم' })).toBe('equity');
    expect(classifyFundType({ typeNameAr: 'صندوق سوق نقدي' })).toBe('money-market');
    expect(classifyFundType({ typeNameAr: 'صندوق نقدي' })).toBe('money-market');
    expect(classifyFundType({ typeNameAr: 'صندوق دخل ثابت' })).toBe('fixed-income');
    expect(classifyFundType({ typeNameAr: 'صندوق دخل ثابت بالدولار' })).toBe('fixed-income-usd');
    expect(classifyFundType({ typeNameAr: 'صندوق دخل ثابت باليورو' })).toBe('fixed-income-eur');
    expect(classifyFundType({ typeNameAr: 'صندوق متوازن' })).toBe('balanced');
    expect(classifyFundType({ typeNameAr: 'صندوق ذهب' })).toBe('gold');
    expect(classifyFundType({ typeNameAr: 'صندوق فضة' })).toBe('silver');
    expect(classifyFundType({ typeNameAr: 'صندوق الحفاظ على رأس المال' })).toBe('capital-preservation');
    expect(classifyFundType({ typeNameAr: 'صندوق خيري' })).toBe('charitable');
    expect(classifyFundType({ typeNameAr: 'صندوق معادن نفيسة', nameAr: 'صندوق مباشر للفضة' })).toBe('silver');
    expect(classifyFundType({ typeNameAr: 'صندوق معادن نفيسة', nameAr: 'صندوق سبائك ذهب' })).toBe('gold');
  });

  it('builds descending type stats with relative percentage and matches multi-select filters', () => {
    const sample = [
      { typeNameAr: 'صندوق أسهم' },
      { typeNameAr: 'صندوق أسهم' },
      { typeNameAr: 'صندوق أسهم' },
      { typeNameAr: 'صندوق سوق نقدي' },
      { typeNameAr: 'صندوق نقدي' },
      { typeNameAr: 'صندوق ذهب' },
    ];
    const stats = buildFundTypeStats(sample);
    expect(stats[0]).toEqual({ id: 'equity', label: 'صناديق الأسهم', count: 3, pct: 100 });
    expect(stats[1]).toEqual({ id: 'money-market', label: 'صناديق السوق النقدي', count: 2, pct: 67 });
    expect(stats[2].id).toBe('gold');
    expect(stats[2].count).toBe(1);

    expect(matchesFundTypes({ typeNameAr: 'صندوق ذهب' }, [])).toBe(true);
    expect(matchesFundTypes({ typeNameAr: 'صندوق ذهب' }, ['equity', 'gold'])).toBe(true);
    expect(matchesFundTypes({ typeNameAr: 'صندوق أسهم' }, ['gold'])).toBe(false);
  });
});

describe('hierarchical fund category tree and matching', () => {
  it('classifies equity index, equity sector, equity active, metals, and fixed-income paths', () => {
    expect(
      classifyFundCategoryPath({
        slug: 'kenz-egx33-shariah-fund',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق كنز شريعة',
      })
    ).toEqual(['equity', 'equity-index', 'index-egx33']);

    expect(
      classifyFundCategoryPath({
        slug: 'beltone-real-estate',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق بلتون العقاري',
      })
    ).toEqual(['equity', 'equity-sector', 'sector-real-estate']);

    expect(
      classifyFundCategoryPath({
        slug: 'mubasher-equity-fund',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق مباشر للأسهم',
      })
    ).toEqual(['equity', 'equity-active']);

    expect(classifyFundCategoryPath({ typeNameAr: 'صندوق ذهب' })).toEqual(['metals', 'gold']);
    expect(classifyFundCategoryPath({ typeNameAr: 'صندوق فضة' })).toEqual(['metals', 'silver']);
    expect(classifyFundCategoryPath({ typeNameAr: 'صندوق دخل ثابت بالدولار' })).toEqual([
      'fixed-income',
      'fixed-income-usd',
    ]);

    expect(
      classifyFundCategoryPath({
        slug: 'ci-financial-fintech-sectoral-fund-cff',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق سي آي مال ومدفوعات رقمية القطاعي',
      })
    ).toEqual(['equity', 'equity-sector', 'sector-financial']);

    expect(
      classifyFundCategoryPath({
        slug: 'CI-exporters-sectorial-fund',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق سي اي تصدير',
      })
    ).toEqual(['equity', 'equity-sector', 'sector-exporters']);

    expect(
      classifyFundCategoryPath({
        slug: 'efg-hermes-islamic-equity-fund',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق هيرميس لأسهم الشريعة',
      })
    ).toEqual(['equity', 'equity-index', 'index-egx33']);

    expect(
      classifyFundCategoryPath({
        slug: 'azimut-az-lv-equity-opportunities-fund',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق أزيموت AZ-LV لفرص الأسهم منخفضة التقلبات السعرية',
      })
    ).toEqual(['equity', 'equity-index', 'index-egx35']);
  });

  it('builds a descending hierarchical tree and matches parent or leaf category selections', () => {
    const sample = [
      { slug: 'kenz-egx33-shariah-fund', typeNameAr: 'صندوق أسهم', nameAr: 'صندوق كنز شريعة' },
      { slug: 'mubasher-equity-fund', typeNameAr: 'صندوق أسهم', nameAr: 'صندوق مباشر للأسهم' },
      { typeNameAr: 'صندوق ذهب', nameAr: 'صندوق سبائك' },
      { typeNameAr: 'صندوق فضة', nameAr: 'صندوق فضة' },
    ];
    const tree = buildFundCategoryTree(sample);
    const equityNode = tree.find((n) => n.id === 'equity');
    const metalsNode = tree.find((n) => n.id === 'metals');
    expect(equityNode?.count).toBe(2);
    expect(equityNode?.children.map((c) => c.id)).toEqual(
      expect.arrayContaining(['equity-index', 'equity-active'])
    );
    expect(metalsNode?.count).toBe(2);
    expect(metalsNode?.children.map((c) => c.id)).toEqual(['gold', 'silver']);
    expect(getFundCategoryLabel('metals')).toBe('صناديق المعادن');

    // Selecting parent 'metals' matches both gold and silver
    expect(matchesFundCategoryIds({ typeNameAr: 'صندوق ذهب' }, ['metals'])).toBe(true);
    expect(matchesFundCategoryIds({ typeNameAr: 'صندوق فضة' }, ['metals'])).toBe(true);
    // Selecting leaf 'silver' matches only silver
    expect(matchesFundCategoryIds({ typeNameAr: 'صندوق ذهب' }, ['silver'])).toBe(false);
    expect(matchesFundCategoryIds({ typeNameAr: 'صندوق فضة' }, ['silver'])).toBe(true);
  });
});

describe('selectSimilarFunds', () => {
  it('excludes current fund, prioritizes API similarFunds, and fills up to limit by category + shariah + return', () => {
    const current = {
      slug: 'beltone-wafra',
      typeNameAr: 'صندوق أسهم',
      nameAr: 'صندوق بلتون وفرة لمؤشر الشريعة EGX33',
      isIslamic: true,
    };
    const apiSimilar = [
      { slug: 'beltone-wafra', nameAr: 'self-should-be-excluded', isIslamic: true, return1Y: 99 },
      { slug: 'misr-shariah-equity-fund', nameAr: 'صندوق مصر شريعة إكويتي', isIslamic: true, return1Y: 22 },
    ];
    const candidates = [
      { slug: 'kenz-egx33-shariah-fund', typeNameAr: 'صندوق أسهم', nameAr: 'صندوق كنز شريعة EGX33', isIslamic: true, return1Y: 25 },
      { slug: 'mubasher-equity-fund', typeNameAr: 'صندوق أسهم', nameAr: 'صندوق مباشر للأسهم', isIslamic: false, return1Y: 46 },
      { slug: 'efg-hermes-islamic-equity-fund', typeNameAr: 'صندوق أسهم', nameAr: 'صندوق هيرميس لأسهم الشريعة', isIslamic: true, return1Y: 18 },
      { slug: 'other-mmf', typeNameAr: 'صندوق سوق نقدي', nameAr: 'صندوق نقدي', isIslamic: false, return1Y: 20 },
      { slug: 'gold-fund', typeNameAr: 'صندوق ذهب', nameAr: 'صندوق ذهب', isIslamic: true, return1Y: 40 },
    ];

    const res = selectSimilarFunds(current, apiSimilar, candidates, 4);
    expect(res).toHaveLength(4);
    expect(res.some((r) => r.slug === 'beltone-wafra')).toBe(false);
    expect(res[0].slug).toBe('misr-shariah-equity-fund');
    expect(res.map((r) => r.slug)).toContain('kenz-egx33-shariah-fund');
    expect(res.map((r) => r.slug)).toContain('efg-hermes-islamic-equity-fund');
  });

  it('excludes Starta alternate-slug duplicates of the current fund (e.g. beltone-wafra vs 6149-beltone-egx33-shariah-issuance-1-wafra)', () => {
    const current = {
      slug: 'beltone-wafra',
      typeNameAr: 'صندوق أسهم',
      nameAr: 'صندوق بلتون وفرة',
      isIslamic: true,
    };
    const candidates = [
      {
        slug: '6149-beltone-egx33-shariah-issuance-1-wafra',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق بلتون وفرة',
        isIslamic: true,
        returnYtd: 32.03,
      },
      {
        slug: 'misr-shariah-equity-fund',
        typeNameAr: 'صندوق أسهم',
        nameAr: 'صندوق مصر شريعة إكويتي',
        isIslamic: true,
        returnYtd: 32.52,
      },
    ];
    const res = selectSimilarFunds(current, [], candidates, 4);
    expect(res.some((r) => r.slug.includes('wafra'))).toBe(false);
    expect(res.map((r) => r.slug)).toEqual(['misr-shariah-equity-fund']);
  });
});

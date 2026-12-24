import type { FundAboutDto } from '@meezan/core/contracts/market/FundAboutDto';
import type { Lang } from '@meezan/core/contracts/common/Lang';

type About = Omit<FundAboutDto, 'similar'>;

/** One fund with everything, so the page can be seen without a server. The others have no text yet. */
const known: Record<string, Record<Lang, About>> = {
  BWA: {
    ar: {
      description: 'صندوق أسهم مفتوح متوافق مع الشريعة، بيمشي ورا مؤشر EGX 33.\n\nفيه أكبر 33 شركة متوافقة مع الشريعة في السوق المصري، من حوالي 16 قطاع.',
      limits: [{ name: 'أسهم مؤشر EGX33', min: 90, max: 100, isDefensive: false }, { name: 'السيولة وأدواتها قصيرة الأجل', min: 0, max: 10, isDefensive: true }],
      rules: ['بحد أقصى 15% في شركة واحدة.'], documents: [{ url: 'https://example.com/prospectus.pdf' }],
    },
    en: {
      description: 'An open-ended Shariah-compliant stock fund that follows the EGX 33 index.\n\nIt holds the 33 largest compliant companies in Egypt, from about 16 sectors.',
      limits: [{ name: 'EGX 33 stocks', min: 90, max: 100, isDefensive: false }, { name: 'Cash and short-term instruments', min: 0, max: 10, isDefensive: true }],
      rules: ['At most 15% in one company.'], documents: [{ url: 'https://example.com/prospectus.pdf' }],
    },
  },
};

export const aboutFund = (code: string, lang: Lang): About => known[code]?.[lang] ?? { limits: [], rules: [], documents: [] };

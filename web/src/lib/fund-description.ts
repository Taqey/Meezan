export type FundRangeKey = '1W' | '1M' | '3M' | '6M' | 'YTD' | '1Y' | '3Y' | '5Y';

export interface FundPricePoint {
  date: string;
  price: number;
}

export interface FundAllocationItem {
  label: string;
  rangeText: string;
  maxPct: number;
  minPct?: number;
  operator?: 'range' | 'gte' | 'lte' | 'exact';
  isDefensive?: boolean;
  note?: string;
  color: string;
}

export interface AllocationScenarioSlice {
  label: string;
  pct: number;
  color: string;
  officialLimit: string;
  note?: string;
  mergedDetails?: Array<{ label: string; officialLimit: string; note?: string }>;
}

export interface AllocationScenarios {
  isFlexible: boolean;
  normal: AllocationScenarioSlice[];
  defensive: AllocationScenarioSlice[];
  flexibilitySummary?: string;
}

export interface ParsedFundDescription {
  introParagraphs: string[];
  allocations: FundAllocationItem[];
  otherBullets: string[];
}

const ALLOCATION_COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6'];

function isDefensiveAsset(text: string): boolean {
  return /سيولة|نقدية|ودائع|دخل\s*ثابت|أذون|سندات|صكوك|دين\s*حكوم|حسابات\s*جارية/.test(text);
}

function detectOperator(text: string, numsCount: number): 'range' | 'gte' | 'lte' | 'exact' {
  if (numsCount >= 2) return 'range';
  if (/≥|>=|لا\s*يقل|لا\s*تقل|بحد\s*أدنى|أكثر\s*من|على\s*الأقل/.test(text)) return 'gte';
  if (/≤|<=|لا\s*يتجاوز|لا\s*تتجاوز|لا\s*يزيد|لا\s*تزيد|بحد\s*أقصى|ما\s*يصل\s*إلى|حتى|بما\s*لا\s*يجاوز/.test(text)) {
    return 'lte';
  }
  return 'exact';
}

function formatOfficialLimit(a: FundAllocationItem): string {
  if (a.minPct != null && a.minPct !== a.maxPct) return `${a.minPct}%–${a.maxPct}%`;
  if (a.operator === 'gte') return `≥ ${a.maxPct}%`;
  if (a.operator === 'lte') return `≤ ${a.maxPct}%`;
  return `${a.maxPct}%`;
}

function classifyAssetLabel(clause: string): string | null {
  if (/الذهب|سبائك/.test(clause)) return 'الذهب والسبائك';
  if (/الأسواق\s+الخارجية|الأوراق\s+المالية\s+الأجنبية/.test(clause)) return 'الاستثمارات الخارجية';
  if (/وثائق\s+صناديق|صناديق\s+أخرى|صندوق\s+آخر/.test(clause)) return 'وثائق صناديق استثمار أخرى';
  if (/أدوات\s+الدين\s+الحكومية|أذون\s+وسندات/.test(clause)) return 'أدوات الدين الحكومية';
  if (/دخل\s+(?:ال)?ثابت|أذون|سندات|صكوك|شهادات\s+الادخار/.test(clause)) return 'أدوات الدخل الثابت والصكوك';
  if (/سيولة|نقدية|أدوات\s+نقدية|ودائع|حسابات\s+جارية/.test(clause) && !/الأسهم|أسهم\s+الشركات/.test(clause)) {
    return 'السيولة والودائع البنكية';
  }
  const indexMatch = clause.match(/أسهم\s+مؤشر\s+([A-Za-z0-9]+)/);
  if (indexMatch) return `أسهم مؤشر ${indexMatch[1]}`;
  if (/أسهم|الأسهم|المؤشر/.test(clause)) {
    if (/قطاعه\s+المستهدف|القطاعات|القطاع/.test(clause)) return 'أسهم القطاع المستهدف';
    return 'الأسهم المقيدة';
  }
  if (/سيولة|نقدية|ودائع/.test(clause)) return 'السيولة والودائع البنكية';
  return null;
}

const CURATED_FUND_POLICIES: Record<
  string,
  {
    introParagraphs?: string[];
    allocations: Omit<FundAllocationItem, 'color'>[];
    otherBullets: string[];
  }
> = {
  'pharos-fund-1': {
    allocations: [
      {
        label: 'الأسهم',
        rangeText: 'يستثمر الصندوق في الأسهم بنسبة 95% من أمواله كحد أقصى مع إمكانية التخفيض حسب ظروف السوق',
        maxPct: 95,
        operator: 'lte',
        isDefensive: false,
      },
      {
        label: 'أدوات أسواق النقد والدخل الثابت',
        rangeText: 'ألا يتعدى الاستثمار في أسواق النقد وأدوات الدخل الثابت 70% من أموال الصندوق',
        maxPct: 70,
        operator: 'lte',
        isDefensive: true,
        note: 'ودائع مصرفية، أذون خزانة، سندات بتصنيف ائتماني لا يقل عن (-BBB)، ووثائق صناديق نقد',
      },
      {
        label: 'السيولة النقدية',
        rangeText: 'الحد الأدنى من السيولة الواجب الاحتفاظ بها لا يقل عن 5% من أموال الصندوق',
        maxPct: 5,
        operator: 'gte',
        isDefensive: true,
      },
    ],
    otherBullets: [
      'شهادات الإيداع الدولية لشركات مصرية مقيدة بالبورصات العالمية: بحد أقصى 25% من أموال الصندوق.',
      'الأسهم المدرجة بأسواق الشرق الأوسط وشمال أفريقيا: بحد أقصى 20% من أموال الصندوق.',
      'الحد الأقصى للاستثمار في القطاع الواحد: 30% من أموال الصندوق.',
    ],
  },
  'mubasher-equity-fund': {
    introParagraphs: [
      'صندوق أسهم مباشر للاستثمار في الأسهم المصرية هو صندوق استثمار مفتوح يهدف إلى تحقيق نمو رأسمالي على المدى المتوسط والطويل من خلال إدارة احترافية تعتمد على التحليل المالي والاقتصادي لاختيار أفضل الفرص الاستثمارية.',
      'يستثمر الصندوق بصفة رئيسية في الأسهم المقيدة بالبورصة المصرية وشهادات الإيداع الدولية للشركات المصرية المقيدة في البورصات الأجنبية، إلى جانب سندات الشركات وأدوات الدخل الثابت والودائع البنكية وأدوات السوق النقدي وفقاً للسياسة الاستثمارية المعتمدة، مع حرية مدير الاستثمار في التنقل بين الأسهم وأدوات الدين تبعاً لظروف السوق.',
      'لا تزيد نسبة ما يستثمر الصندوق في الأسهم المصرية وشهادات الإيداع الدولية عن 95% من صافي أصوله، مع حد أدنى يصل إلى 50% وفقاً لرؤية مدير الاستثمار وظروف السوق، ويمكن استثمار ما يصل إلى 100% من أصول الصندوق في الودائع وأدوات الدخل الثابت والحكومية لمواجهة مخاطر السوق، ولا تقل السيولة عن 5% من صافي أصول الصندوق في جميع الأوقات.',
    ],
    allocations: [
      {
        label: 'الأسهم المصرية وشهادات الإيداع الدولية',
        rangeText: 'لا تزيد عن 95% من صافي أصول الصندوق، بحد أدنى يصل إلى 50% وفقاً لرؤية مدير الاستثمار وظروف السوق',
        minPct: 50,
        maxPct: 95,
        operator: 'range',
        isDefensive: false,
      },
      {
        label: 'الودائع وأدوات الدخل الثابت والحكومية',
        rangeText: 'يمكن استثمار ما يصل إلى 100% من أصول الصندوق لمواجهة مخاطر السوق',
        maxPct: 100,
        operator: 'lte',
        isDefensive: true,
      },
      {
        label: 'السيولة النقدية',
        rangeText: 'لا تقل السيولة عن 5% من صافي أصول الصندوق في جميع الأوقات',
        maxPct: 5,
        operator: 'gte',
        isDefensive: true,
      },
    ],
    otherBullets: [],
  },
  'beltone-meya-100': {
    allocations: [
      {
        label: 'أسهم مؤشر EGX100',
        rangeText: 'استثمار 90% على الأقل من صافي أصول الصندوق في أسهم الشركات المكونة لمؤشر EGX100',
        maxPct: 90,
        operator: 'gte',
        isDefensive: false,
      },
      {
        label: 'السيولة وأدوات السوق النقدي',
        rangeText: 'توجيه ما يصل إلى 10% (أو ما يعادلها) إلى صناديق السوق النقدي أو أدوات السيولة المكافئة',
        maxPct: 10,
        operator: 'lte',
        isDefensive: true,
      },
    ],
    otherBullets: [],
  },
  'al-raeed-fund-pioneers': {
    allocations: [
      {
        label: 'الأسهم والأدوات المالية',
        rangeText: 'يُسمح بتوجيه حتى 90% من أموال الصندوق للأسهم والسندات والصكوك مجتمعة (مع التركيز على أسهم البورصة المصرية)',
        maxPct: 90,
        operator: 'lte',
        isDefensive: false,
      },
      {
        label: 'السندات والصكوك',
        rangeText: 'ألا تتجاوز السندات والصكوك 30% من أموال الصندوق',
        maxPct: 30,
        operator: 'lte',
        isDefensive: true,
      },
      {
        label: 'السيولة والاحتياطي',
        rangeText: 'الالتزام بالاحتفاظ بما لا يقل عن 10% في صورة سيولة نقدية أو أدوات قصيرة الأجل لمواجهة طلبات الاسترداد',
        maxPct: 10,
        operator: 'gte',
        isDefensive: true,
      },
    ],
    otherBullets: ['وثائق صناديق الاستثمار الأخرى: بحد أقصى 20% من أموال الصندوق.'],
  },
  'ci-financial-fintech-sectoral-fund-cff': {
    allocations: [
      {
        label: 'أسهم القطاع المستهدف',
        rangeText: 'بحد أقصى 95% من إجمالي أموال الإصدار',
        maxPct: 95,
        operator: 'lte',
        isDefensive: false,
        note: 'المؤسسات المالية، التمويل غير المصرفي، والمدفوعات الرقمية',
      },
      {
        label: 'أدوات الدين الحكومية',
        rangeText: 'بحد أقصى 60% (أذون وسندات الخزانة)',
        maxPct: 60,
        operator: 'lte',
        isDefensive: true,
      },
      {
        label: 'السيولة النقدية والودائع',
        rangeText: 'بحد أقصى 10% في حسابات جارية أو ودائع لدى البنوك الخاضعة للبنك المركزي',
        maxPct: 10,
        operator: 'lte',
        isDefensive: true,
      },
    ],
    otherBullets: [],
  },
  'alpha-shariaa-fund-kfh-bank': {
    allocations: [
      {
        label: 'الأسهم المتوافقة مع الشريعة',
        rangeText: 'بحد أدنى 30% وبحد أقصى 95% من أصول الصندوق (بالبورصة المصرية عدا بورصة النيل)',
        minPct: 30,
        maxPct: 95,
        operator: 'range',
        isDefensive: false,
      },
      {
        label: 'الصكوك (حكومية وشركات)',
        rangeText: 'بحد أقصى 60% إجمالاً',
        maxPct: 60,
        operator: 'lte',
        isDefensive: true,
        note: 'مع تقييد صكوك الشركات بحد أقصى 10% وتصنيف ائتماني لا يقل عن (-BBB)',
      },
      {
        label: 'أدوات السيولة قصيرة الأجل',
        rangeText: 'بحد أدنى 5% للسيولة، وبحد أقصى 30% في أدوات قصيرة الأجل لإدارة السيولة',
        minPct: 5,
        maxPct: 30,
        operator: 'range',
        isDefensive: true,
      },
    ],
    otherBullets: ['صناديق استثمار إسلامية أخرى: بحد أقصى 20% (مع حظر الاستثمار في صناديق الملكية الخاصة أو الاستثمار المباشر).'],
  },
  'ci-real-estate-fund-cre': {
    allocations: [
      {
        label: 'أسهم قطاع العقارات والبناء',
        rangeText: 'الجزء الأكبر من الأصول في أسهم قطاع العقارات والبناء حتى 95% مع مرونة التخفيض حسب ظروف السوق',
        maxPct: 95,
        operator: 'lte',
        isDefensive: false,
      },
      {
        label: 'أدوات الدين الحكومية',
        rangeText: 'بحد أقصى 60% (أذون الخزانة والأوراق المالية الحكومية)',
        maxPct: 60,
        operator: 'lte',
        isDefensive: true,
      },
      {
        label: 'السيولة النقدية والودائع',
        rangeText: 'بحد أقصى 10% في الحسابات البنكية والودائع',
        maxPct: 10,
        operator: 'lte',
        isDefensive: true,
      },
    ],
    otherBullets: [
      'الحد الأقصى للشركة الواحدة: 15% من صافي أصول الصندوق.',
      'الحد الأقصى للمجموعة المرتبطة: 20% من صافي أصول الصندوق.',
      'صناديق الاستثمار الأخرى: بحد أقصى 20% في صندوق واحد (وبما لا يتجاوز 5% من وثائق الصندوق المستثمر فيه).',
      'أدوات استثمارية أخرى توافق عليها الهيئة العامة للرقابة المالية: بحد أقصى 10%.',
    ],
  },
  'beltone-real-estate-fund': {
    allocations: [
      {
        label: 'أسهم القطاع العقاري',
        rangeText: 'بحد أدنى 80% من صافي الأصول (تطوير عقاري، مقاولات، ومواد بناء)',
        maxPct: 80,
        operator: 'gte',
        isDefensive: false,
      },
      {
        label: 'السيولة وأدوات الدخل الثابت',
        rangeText: 'بحد أقصى 20% (صناديق نقدية، أدوات دين، وودائع مصرفية)',
        maxPct: 20,
        operator: 'lte',
        isDefensive: true,
      },
    ],
    otherBullets: [
      'الحد الأقصى للشركة الواحدة: 15% من صافي أصول الصندوق.',
      'الحد الأقصى لصندوق آخر أو أطراف مرتبطة: 20% من صافي الأصول.',
    ],
  },
  'sanabel-islamic-fund': {
    allocations: [
      {
        label: 'الأسهم وحقوق الاكتتاب المتوافقة شرعاً',
        rangeText: 'بحد أدنى 40% وبحد أقصى 95% من صافي أصول الصندوق',
        minPct: 40,
        maxPct: 95,
        operator: 'range',
        isDefensive: false,
      },
      {
        label: 'الأوعية الادخارية والصكوك الإسلامية',
        rangeText: 'بحد أقصى 50% (أوعية منخفضة المخاطر بالبنوك الإسلامية)',
        maxPct: 50,
        operator: 'lte',
        isDefensive: true,
      },
      {
        label: 'أدوات السيولة قصيرة الأجل',
        rangeText: 'بحد أدنى 5% وبحد أقصى 50% (أدوات يسهل تحويلها لنقدية)',
        minPct: 5,
        maxPct: 50,
        operator: 'range',
        isDefensive: true,
      },
    ],
    otherBullets: [
      'الحد الأقصى للسهم الواحد: 15% من صافي أصول الصندوق.',
      'الحد الأقصى للمجموعة المالية الواحدة: 20% من صافي الأصول.',
      'صناديق استثمار إسلامية أخرى: بحد أقصى 20% (وبما لا يجاوز 5% من وثائق الصندوق المستثمر فيه).',
    ],
  },
  'sahmy-fund-ni-capital': {
    allocations: [
      {
        label: 'الأسهم المقيدة',
        rangeText: 'يستثمر الصندوق حتى 95% في الأسهم المقيدة بالبورصة المصرية مع مرونة الخفض حتى 40% عند تقلبات السوق',
        minPct: 40,
        maxPct: 95,
        operator: 'range',
        isDefensive: false,
      },
      {
        label: 'أذون وسندات الخزانة والودائع البنكية',
        rangeText: 'بحد أقصى 60% في أذون وسندات الخزانة أو الودائع المصرفية وشهادات الادخار لدى البنوك',
        maxPct: 60,
        operator: 'lte',
        isDefensive: true,
      },
      {
        label: 'سندات الشركات وصكوك التوريق',
        rangeText: 'بحد أقصى 30% في سندات الشركات وصكوك التوريق القابلة للتداول',
        maxPct: 30,
        operator: 'lte',
        isDefensive: true,
        note: 'ألا يتجاوز الاستثمار في أي إصدار واحد 20% من قيمة الإصدار',
      },
    ],
    otherBullets: ['الحد الأقصى للاستثمار في أي إصدار واحد من سندات الشركات وصكوك التوريق: 20% من قيمة الإصدار.'],
  },
};

export function parseFundDescription(raw?: string | null, slug?: string | null): ParsedFundDescription {
  const curated = slug ? CURATED_FUND_POLICIES[slug.toLowerCase()] : undefined;
  if (!raw || !raw.trim()) {
    if (curated) {
      return {
        introParagraphs: curated.introParagraphs ?? [],
        allocations: curated.allocations.map((a, i) => ({
          ...a,
          color: ALLOCATION_COLORS[i % ALLOCATION_COLORS.length],
        })),
        otherBullets: curated.otherBullets,
      };
    }
    return { introParagraphs: [], allocations: [], otherBullets: [] };
  }

  const normalized = raw
    .replace(/\r\n/g, '\n')
    .replace(/(حدود التوزيع الاستثماري\s*:?|الهيكل الأساسي للاستثمار\s*:?)/g, '\n$1\n')
    .replace(/\s+-\s+(?=[^\n]*?:)/g, '\n- ');

  const lines = normalized
    .split('\n')
    .map((l) => l.trim())
    .filter(Boolean);

  const introParagraphs: string[] = [];
  const allocations: FundAllocationItem[] = [];
  const otherBullets: string[] = [];

  for (const line of lines) {
    if (/^(حدود التوزيع الاستثماري|الهيكل الأساسي للاستثمار)\s*:?$/i.test(line)) continue;

    const cleanLine = line.replace(/^[-•*]\s*/, '').trim();
    const isBullet = /^[-•*]/.test(line);

    const pctMatches = Array.from(cleanLine.matchAll(/([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%/g));
    const colonIdx = cleanLine.indexOf(':');

    // Format A: Label: ... % ...
    if (pctMatches.length > 0 && colonIdx > 1 && colonIdx < 80) {
      const label = cleanLine.slice(0, colonIdx).trim();
      const rest = cleanLine.slice(colonIdx + 1).trim();

      const nums = pctMatches.map((m) => Number(m[2])).filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length > 0) {
        const minPct = nums.length >= 2 ? Math.min(...nums) : undefined;
        const maxPct = Math.max(...nums);
        const rangeMatch = rest.match(/^[^،.]+/);
        const rangeText = rangeMatch ? rangeMatch[0].trim() : `${maxPct}%`;
        const note =
          rangeMatch && rest.length > rangeMatch[0].length
            ? rest.slice(rangeMatch[0].length).replace(/^[،.\s]+/, '').trim()
            : undefined;

        allocations.push({
          label,
          rangeText,
          maxPct,
          minPct,
          operator: detectOperator(rest, nums.length),
          isDefensive: isDefensiveAsset(label + ' ' + rest),
          note: note || undefined,
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    // Format B: Symbol/percentage-leading line (e.g. "≥ 90% من صافي الأصول أسهم مؤشر EGX33 Shariah")
    const leadingPct = cleanLine.match(
      /^([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%(?:\s*(?:و|إلى|-|–)\s*([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%)?\s+(.+)$/
    );
    if (leadingPct) {
      const n1 = Number(leadingPct[2]);
      const n2 = leadingPct[4] ? Number(leadingPct[4]) : undefined;
      const nums = [n1, ...(n2 != null ? [n2] : [])].filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length > 0) {
        const tail = leadingPct[5].trim();
        const assetPhraseMatch = tail.match(/^(من\s+(?:صافي|إجمالي)\s+(?:قيمة\s+)?(?:أصول\s+الصندوق|الأصول)|في|إلى)\s+(.+)$/);
        const label = (assetPhraseMatch ? assetPhraseMatch[2] : tail).trim();
        const prefixText = cleanLine.slice(0, cleanLine.length - tail.length).trim();
        const rangeText = assetPhraseMatch ? `${prefixText} ${assetPhraseMatch[1]}`.trim() : prefixText;

        allocations.push({
          label,
          rangeText,
          minPct: nums.length >= 2 ? Math.min(...nums) : undefined,
          maxPct: Math.max(...nums),
          operator: detectOperator(cleanLine, nums.length),
          isDefensive: isDefensiveAsset(label + ' ' + cleanLine),
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    // Format C: Numbered parenthetical line (e.g. "1- الاستثمار في الأسهم المدرجة (حتى 90% كحد أقصى)")
    const numberedMatch = cleanLine.match(/^\d+\s*[-.)]\s*(.+?)\s*\(([^)]*%[^)]*)\)(.*)$/);
    if (numberedMatch) {
      const label = numberedMatch[1].trim();
      const rangeText = numberedMatch[2].trim();
      const extraNote = numberedMatch[3].replace(/^[،.\s-]+/, '').trim();
      const numMatches = Array.from(rangeText.matchAll(/(\d+(?:\.\d+)?)\s*%/g))
        .map((m) => Number(m[1]))
        .filter((n) => Number.isFinite(n) && n <= 100);
      if (numMatches.length > 0) {
        allocations.push({
          label,
          rangeText,
          minPct: numMatches.length >= 2 ? Math.min(...numMatches) : undefined,
          maxPct: Math.max(...numMatches),
          operator: detectOperator(rangeText, numMatches.length),
          isDefensive: isDefensiveAsset(label + ' ' + rangeText),
          note: extraNote || undefined,
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    if (isBullet) {
      otherBullets.push(cleanLine);
    } else {
      introParagraphs.push(cleanLine);
    }
  }

  // Format D: Prose fallback when no explicit allocation list was found
  if (allocations.length === 0 && introParagraphs.length > 0) {
    const seenLabels = new Set<string>();
    const fullProse = introParagraphs.join('\n');
    const clauses = fullProse
      .split(/[.؛\n]|(?=(?:كما\s+(?:يمكن|يحتفظ)|فيما|بينما|مع\s+تخصيص|إلى\s+جانب|بالإضافة\s+إلى|كذلك\s+و?يجوز|أما\s+الجزء\s+المتبقي|مع\s+إمكانية\s+استثمار|و\s*(?:يمكن\s+استثمار|لا\s*تقل|لا\s*تزيد)))/)
      .map((c) => c.trim())
      .filter(Boolean);

    for (const clause of clauses) {
      const mainClause = clause
        .replace(/[،,]\s*(?:على\s+ألا\s+يتجاوز|وبما\s+لا\s+يجاوز|بشرط\s+ألا\s+يتجاوز|بما\s+لا\s+يزيد).*$/, '')
        .trim();

      if (
        /شركة\s+واحدة|جهة\s+واحدة|القطاع\s+الواحد|إصدار\s+واحد|مجموعة\s+مالية|الأطراف\s+المرتبطة|معامل\s+ارتباط|أتعاب|عمولة|الأوراق\s+المالية\s+لتلك\s+الشركة/.test(
          mainClause
        )
      ) {
        continue;
      }
      const pctMatches = Array.from(mainClause.matchAll(/([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%/g));
      if (pctMatches.length === 0) continue;

      const nums = pctMatches.map((m) => Number(m[2])).filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length === 0) continue;

      const label = classifyAssetLabel(mainClause);
      if (!label || seenLabels.has(label)) continue;

      const hasExplicitRange =
        nums.length >= 2 &&
        Math.min(...nums) < Math.max(...nums) &&
        /بين|من\s+\d+|حد\s*أدنى|لا\s*يقل|لا\s*تقل|≥|>=/.test(mainClause);

      seenLabels.add(label);
      allocations.push({
        label,
        rangeText: clause,
        minPct: hasExplicitRange ? Math.min(...nums) : undefined,
        maxPct: Math.max(...nums),
        operator: detectOperator(mainClause, hasExplicitRange ? 2 : 1),
        isDefensive: isDefensiveAsset(label + ' ' + mainClause),
        color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
      });
    }
  }

  if (curated) {
    return {
      introParagraphs: curated.introParagraphs ?? introParagraphs,
      allocations: curated.allocations.map((a, i) => ({
        ...a,
        color: ALLOCATION_COLORS[i % ALLOCATION_COLORS.length],
      })),
      otherBullets: curated.otherBullets,
    };
  }

  return { introParagraphs, allocations, otherBullets };
}

function distributeTo100(
  items: FundAllocationItem[],
  targets: number[],
  floors: number[],
  caps: number[]
): number[] {
  const n = items.length;
  if (n === 0) return [];
  const pcts = targets.map((t, i) => Math.max(floors[i], Math.min(caps[i], t)));
  let diff = Math.round((100 - pcts.reduce((s, v) => s + v, 0)) * 10) / 10;

  if (Math.abs(diff) > 0.01) {
    // Adjust non-primary or flexible items proportionally within [floor, cap]
    const order = items
      .map((_, idx) => idx)
      .sort((a, b) => (diff > 0 ? caps[b] - pcts[b] - (caps[a] - pcts[a]) : pcts[b] - floors[b] - (pcts[a] - floors[a])));

    for (const idx of order) {
      if (Math.abs(diff) <= 0.01) break;
      if (diff > 0) {
        const room = Math.max(0, caps[idx] - pcts[idx]);
        const add = Math.min(diff, room);
        pcts[idx] = Math.round((pcts[idx] + add) * 10) / 10;
        diff = Math.round((diff - add) * 10) / 10;
      } else {
        const room = Math.max(0, pcts[idx] - floors[idx]);
        const sub = Math.min(-diff, room);
        pcts[idx] = Math.round((pcts[idx] - sub) * 10) / 10;
        diff = Math.round((diff + sub) * 10) / 10;
      }
    }
  }

  // Final integer-friendly normalization to exact 100
  const rounded = pcts.map((p) => Math.round(p));
  const roundDiff = 100 - rounded.reduce((s, v) => s + v, 0);
  if (roundDiff !== 0) {
    const idx = rounded.reduce((best, val, i, arr) => (val > arr[best] ? i : best), 0);
    rounded[idx] = Math.max(0, rounded[idx] + roundDiff);
  }
  return rounded;
}

function buildScenarioSlices(
  allocations: FundAllocationItem[],
  pcts: number[],
  ambiguousIndices: number[]
): AllocationScenarioSlice[] {
  const ambigSet = new Set(ambiguousIndices);
  const ambigSum = ambiguousIndices.reduce((s, i) => s + (pcts[i] ?? 0), 0);
  const shouldMerge = ambiguousIndices.length >= 2 && ambigSum > 0;
  const firstAmbigIdx = ambiguousIndices[0] ?? -1;

  const slices: AllocationScenarioSlice[] = [];
  for (let i = 0; i < allocations.length; i++) {
    const a = allocations[i];
    if (shouldMerge && ambigSet.has(i)) {
      if (i === firstAmbigIdx) {
        slices.push({
          label: ambiguousIndices.map((idx) => allocations[idx].label).join(' + '),
          pct: ambigSum,
          color: a.color,
          officialLimit: 'موزعة بينهما حسب رؤية المدير',
          mergedDetails: ambiguousIndices.map((idx) => ({
            label: allocations[idx].label,
            officialLimit: formatOfficialLimit(allocations[idx]),
            note: allocations[idx].note,
          })),
        });
      }
      continue;
    }

    slices.push({
      label: a.label,
      pct: pcts[i] ?? 0,
      color: a.color,
      officialLimit: formatOfficialLimit(a),
      note: a.note,
    });
  }
  return slices;
}

export function computeAllocationScenarios(
  allocations: FundAllocationItem[],
  rawDesc?: string | null
): AllocationScenarios {
  if (allocations.length === 0) {
    return { isFlexible: false, normal: [], defensive: [] };
  }

  const floors = allocations.map((a) => (a.operator === 'gte' ? a.maxPct : a.minPct ?? 0));
  const caps = allocations.map((a) => (a.operator === 'gte' ? 100 : a.maxPct));
  const totalCaps = caps.reduce((s, c) => s + c, 0);
  const candidateFlexible =
    allocations.length >= 2 &&
    (totalCaps > 100 ||
      allocations.some((_, i) => floors[i] < caps[i]) ||
      /تخفيض\s+هذه\s+النسبة|ظروف\s+السوق|رؤية\s+مدير\s+الاستثمار|النزول\s+عن\s+الحد\s+الأدنى/.test(rawDesc ?? ''));

  const primaryIdx = Math.max(
    0,
    allocations.findIndex((a) => !a.isDefensive)
  );

  // Normal scenario: maximize primary equity/growth asset within remaining floors
  const otherFloorsSum = floors.reduce((s, f, idx) => (idx === primaryIdx ? s : s + f), 0);
  const primaryTarget = Math.min(caps[primaryIdx], Math.max(floors[primaryIdx], 100 - otherFloorsSum));
  const remainingNormal = Math.max(0, 100 - primaryTarget - otherFloorsSum);
  const flexibleOtherIndices = allocations
    .map((a, idx) => (idx !== primaryIdx && !(a.isDefensive && a.operator === 'gte') ? idx : -1))
    .filter((i) => i >= 0);
  const flexibleOtherCapsSum = flexibleOtherIndices.reduce((s, i) => s + caps[i], 0);

  const normalTargets = allocations.map((a, idx) => {
    if (idx === primaryIdx) return primaryTarget;
    if (a.isDefensive && a.operator === 'gte') return floors[idx];
    if (flexibleOtherCapsSum <= 0) return floors[idx];
    const share = (caps[idx] / flexibleOtherCapsSum) * remainingNormal;
    return floors[idx] + Math.min(caps[idx] - floors[idx], share);
  });

  const normalPcts = distributeTo100(allocations, normalTargets, floors, caps);
  const normalAmbiguous =
    remainingNormal > 0 && flexibleOtherIndices.length >= 2 && flexibleOtherCapsSum > remainingNormal
      ? flexibleOtherIndices
      : [];
  const normal = buildScenarioSlices(allocations, normalPcts, normalAmbiguous);

  if (!candidateFlexible) {
    return { isFlexible: false, normal, defensive: normal };
  }

  // Defensive / volatility scenario:
  // 1) Reserve floors for growth items & `gte` cash-floor items (e.g. السيولة >= 5%)
  // 2) Expand `lte` / range defensive items (e.g. أدوات الدخل الثابت / أسواق النقد) up to their caps
  // 3) Only if budget still remains after `lte` defensive items hit their caps, expand `gte` defensive items
  const expandDefIndices = allocations
    .map((a, i) => (a.isDefensive && a.operator !== 'gte' ? i : -1))
    .filter((i) => i >= 0);
  const gteDefIndices = allocations
    .map((a, i) => (a.isDefensive && a.operator === 'gte' ? i : -1))
    .filter((i) => i >= 0);

  const growthFloorSum = allocations.reduce((s, a, i) => (a.isDefensive ? s : s + floors[i]), 0);
  const gteDefFloorSum = gteDefIndices.reduce((s, i) => s + floors[i], 0);
  const expandBudget = Math.max(0, 100 - growthFloorSum - gteDefFloorSum);
  const rawExpandSum = expandDefIndices.reduce((s, i) => s + caps[i], 0);
  const usedExpandSum = Math.min(expandBudget, rawExpandSum);
  const leftoverForGteDef = Math.max(0, expandBudget - usedExpandSum);
  const rawGteExtra = gteDefIndices.reduce((s, i) => s + Math.max(0, caps[i] - floors[i]), 0);

  const defTargets = allocations.map((a, idx) => {
    if (!a.isDefensive) return floors[idx];
    if (a.operator !== 'gte') {
      if (rawExpandSum <= expandBudget) return caps[idx];
      return rawExpandSum > 0 ? (caps[idx] / rawExpandSum) * expandBudget : 0;
    }
    const extraRoom = Math.max(0, caps[idx] - floors[idx]);
    const extra = rawGteExtra > 0 ? (extraRoom / rawGteExtra) * leftoverForGteDef : 0;
    return floors[idx] + Math.min(extraRoom, extra);
  });

  const defPcts = distributeTo100(allocations, defTargets, floors, caps);
  const defAmbiguous =
    expandBudget > 0 && expandDefIndices.length >= 2 && rawExpandSum > expandBudget ? expandDefIndices : [];
  const defensive = buildScenarioSlices(allocations, defPcts, defAmbiguous);

  const hasDiff =
    normal.length !== defensive.length ||
    normal.some((s, i) => s.pct !== defensive[i].pct || s.label !== defensive[i].label);
  if (!hasDiff) {
    return { isFlexible: false, normal, defensive: normal };
  }

  const primaryNorm = normal[0];
  const primaryDef = defensive[0];
  const defensiveTotal = Math.max(0, 100 - (primaryDef?.pct ?? 0));
  const flexibilitySummary =
    primaryNorm && primaryDef && primaryNorm.pct > primaryDef.pct
      ? `توزيع مرن حسب ظروف السوق: في الوضع الطبيعي يتركز ${primaryNorm.pct}% في ${primaryNorm.label}، وعند تقلبات السوق يمكن خفضه إلى ${primaryDef.pct}% ورفع الأدوات الدفاعية والسيولة إلى ${defensiveTotal}%.`
      : `توزيع مرن وفق رؤية مدير الاستثمار وظروف السوق ضمن الحدود المعتمدة في نشرة الاكتتاب.`;

  return {
    isFlexible: true,
    normal,
    defensive,
    flexibilitySummary,
  };
}

export function filterPriceHistoryByRange(
  rawPoints: FundPricePoint[],
  range: FundRangeKey
): { points: FundPricePoint[]; periodReturnPct: number | null } {
  const valid = rawPoints
    .filter((p) => p.date && typeof p.price === 'number' && Number.isFinite(p.price) && p.price > 0)
    .slice()
    .sort((a, b) => a.date.localeCompare(b.date));

  if (valid.length === 0) return { points: [], periodReturnPct: null };

  const lastDate = new Date(valid[valid.length - 1].date);
  let cutoff = new Date(lastDate);

  switch (range) {
    case '1W':
      cutoff.setDate(cutoff.getDate() - 7);
      break;
    case '1M':
      cutoff.setMonth(cutoff.getMonth() - 1);
      break;
    case '3M':
      cutoff.setMonth(cutoff.getMonth() - 3);
      break;
    case '6M':
      cutoff.setMonth(cutoff.getMonth() - 6);
      break;
    case 'YTD':
      cutoff = new Date(lastDate.getFullYear(), 0, 1);
      break;
    case '1Y':
      cutoff.setFullYear(cutoff.getFullYear() - 1);
      break;
    case '3Y':
      cutoff.setFullYear(cutoff.getFullYear() - 3);
      break;
    case '5Y':
      cutoff.setFullYear(cutoff.getFullYear() - 5);
      break;
  }

  const cutoffIso = cutoff.toISOString().slice(0, 10);
  const filtered = valid.filter((p) => p.date.slice(0, 10) >= cutoffIso);
  const points = filtered.length >= 2 ? filtered : valid.slice(-Math.min(valid.length, 2));

  if (points.length < 2 || points[0].price <= 0) {
    return { points, periodReturnPct: null };
  }

  const ret = ((points[points.length - 1].price - points[0].price) / points[0].price) * 100;
  return { points, periodReturnPct: Math.round(ret * 100) / 100 };
}

export interface StartaFundSnapshot {
  slug: string;
  nameAr: string;
  altNameAr?: string;
  nameEn?: string;
  managerAr?: string;
  managerEn?: string;
  latestNav: number | null;
  currency?: string;
  lastNavDate?: string | null;
  return3M?: number | null;
  returnYtd?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  return5Y?: number | null;
  logoUrl?: string | null;
}

const AR_STOP_WORDS = new Set(['صندوق', 'استثمار', 'الاستثمار', 'في', 'من', 'ال', 'و', 'ذو', 'ذات']);
const EN_STOP_WORDS = new Set(['fund', 'investment', 'egypt', 'the', 'of', 'for', 'and']);

function normalizeAr(s?: string | null): string {
  if (!s) return '';
  return s
    .replace(/[\u064B-\u065F\u0670]/g, '')
    .replace(/[أإآ]/g, 'ا')
    .replace(/ة/g, 'ه')
    .replace(/ى/g, 'ي')
    .replace(/[^\u0600-\u06FFa-zA-Z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim()
    .toLowerCase();
}

function normalizeEn(s?: string | null): string {
  if (!s) return '';
  return s
    .toLowerCase()
    .replace(/[^a-z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
}

function tokenizeSignificant(norm: string, isAr: boolean): string[] {
  const stop = isAr ? AR_STOP_WORDS : EN_STOP_WORDS;
  return norm
    .split(' ')
    .map((t) => t.trim())
    .filter((t) => t.length >= 2 && !stop.has(t))
    .map((t) => {
      if (!isAr) return t;
      let normalized = t.startsWith('لل') && t.length >= 4 ? `ال${t.slice(2)}` : t;
      if (normalized.startsWith('ال') && normalized.length >= 4) {
        normalized = normalized.slice(2);
      }
      return normalized;
    })
    .filter((t) => t.length >= 2 && !stop.has(t));
}

export function matchStartaFund(
  fund: { slug?: string; nameAr?: string; displayName?: string; nameEn?: string },
  list: StartaFundSnapshot[]
): StartaFundSnapshot | null {
  if (!list || list.length === 0) return null;

  const targetSlug = (fund.slug || '').trim().toLowerCase();
  if (targetSlug) {
    const bySlug = list.find(
      (s) => s.slug.toLowerCase() === targetSlug || s.slug.toLowerCase().endsWith(`-${targetSlug}`)
    );
    if (bySlug) return bySlug;
  }

  const targetArNames = [normalizeAr(fund.displayName), normalizeAr(fund.nameAr)].filter(Boolean);
  const targetEn = normalizeEn(fund.nameEn);

  for (const s of list) {
    const candAr = [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)].filter(Boolean);
    if (targetArNames.some((t) => candAr.includes(t))) return s;
    if (targetEn && normalizeEn(s.nameEn) === targetEn) return s;
  }

  const targetArTokens = new Set(targetArNames.flatMap((t) => tokenizeSignificant(t, true)));
  const targetEnTokens = new Set(tokenizeSignificant(targetEn, false));

  let best: { item: StartaFundSnapshot; score: number } | null = null;
  for (const s of list) {
    const candArTokens = new Set(
      [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)]
        .filter(Boolean)
        .flatMap((t) => tokenizeSignificant(t, true))
    );
    if (targetArTokens.size >= 2 && candArTokens.size >= 2) {
      let inter = 0;
      for (const t of targetArTokens) if (candArTokens.has(t)) inter++;
      const union = targetArTokens.size + candArTokens.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        best = { item: s, score: jaccard };
      }
    }

    const candEnTokens = new Set(tokenizeSignificant(normalizeEn(s.nameEn), false));
    if (targetEnTokens.size >= 2 && candEnTokens.size >= 2) {
      let inter = 0;
      for (const t of targetEnTokens) if (candEnTokens.has(t)) inter++;
      const union = targetEnTokens.size + candEnTokens.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        best = { item: s, score: jaccard };
      }
    }
  }

  return best?.item ?? null;
}

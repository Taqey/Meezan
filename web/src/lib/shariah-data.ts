export const SHARIAH_BOARD_FROZEN_TICKERS: readonly string[] = [
  'ADIB',
  'SAUD',
  'FAIT',
  'FAITA',
  'ATLC',
  'AMIA',
];

export type PurificationApproachId = 'dividends-only' | 'received-profits' | 'ownership';

export interface PurificationApproach {
  id: PurificationApproachId;
  shortLabel: string;
  titleAr: string;
  bodies: string[];
  includesDividends: boolean;
  includesCapitalGain: boolean;
  formulaAr: string;
  summaryAr: string;
}

export const PURIFICATION_APPROACHES: readonly PurificationApproach[] = [
  {
    id: 'dividends-only',
    shortLabel: 'مصفّى (التوزيعات فقط)',
    titleAr: 'على التوزيعات فقط أو بنسبة جاهزة',
    bodies: ['مصفّى'],
    includesDividends: true,
    includesCapitalGain: false,
    formulaAr: 'النسبة الجاهزة × التوزيعات النقدية',
    summaryAr: 'مصفّى يعرض نسبة تطهير جاهزة تُطبَّق على التوزيعات النقدية المستلمة فقط.',
  },
  {
    id: 'received-profits',
    shortLabel: 'S&P وبورصة حلال (الأرباح المستلمة)',
    titleAr: 'حسب الأرباح المستلمة',
    bodies: ['إس آند بي (S&P)', 'بورصة حلال'],
    includesDividends: true,
    includesCapitalGain: true,
    formulaAr: 'نسبة التطهير × (التوزيعات النقدية + الربح الرأسمالي المحقق)',
    summaryAr: 'لا يُطهَّر إلا ما قبضته فعلاً: التوزيعات النقدية مع أي ربح رأسمالي تحقق عند البيع.',
  },
  {
    id: 'ownership',
    shortLabel: 'أيوفي AAOIFI (مدة الملكية)',
    titleAr: 'حسب ملكية السهم',
    bodies: ['أيوفي (AAOIFI)'],
    includesDividends: false,
    includesCapitalGain: false,
    formulaAr: 'عدد الأسهم × نصيب السهم السنوي من الإيراد المحظور × (أيام الحيازة ÷ 365)',
    summaryAr: 'يربط التطهير بمدة احتفاظك بالسهم نفسه خلال السنة المالية سواء ربحت أو خسرت.',
  },
];

export const FAISAL_SUB_ROW = {
  titleAr: 'لجنة بنك فيصل',
  bodies: ['بنك فيصل الإسلامي'],
  includesDividends: true,
  includesCapitalGain: true,
  formulaAr: 'نسبة اللجنة × (التوزيعات + الربح الرأسمالي)',
  summaryAr: 'لجنة بنك فيصل تأخذ بالأحوط فتُدخل الربح الرأسمالي أيضاً بالنسب التي يقررها مجلسها.',
} as const;

export interface PurificationCalcInput {
  approach: PurificationApproachId;
  shares: number;
  dividendPerShare: number;
  capitalGain: number;
  impurePct: number;
  annualImpurePerShare: number;
  holdingDays: number;
}

export interface PurificationCalcResult {
  grossDividends: number;
  totalBase: number;
  purificationAmount: number;
  netHalal: number;
  formulaLabel: string;
}

function cleanPositive(v: number): number {
  return Number.isFinite(v) && v > 0 ? v : 0;
}

function round2(v: number): number {
  return Math.round(v * 100) / 100;
}

export function computePurificationByApproach(input: PurificationCalcInput): PurificationCalcResult {
  const shares = cleanPositive(input.shares);
  const dividendPerShare = cleanPositive(input.dividendPerShare);
  const capitalGain = cleanPositive(input.capitalGain);
  const impurePct = cleanPositive(input.impurePct);
  const annualImpurePerShare = cleanPositive(input.annualImpurePerShare);
  const holdingDays = Math.min(365, cleanPositive(input.holdingDays));

  const grossDividends = round2(shares * dividendPerShare);

  if (input.approach === 'dividends-only') {
    const purificationAmount = round2((impurePct / 100) * grossDividends);
    return {
      grossDividends,
      totalBase: grossDividends,
      purificationAmount,
      netHalal: Math.max(0, round2(grossDividends - purificationAmount)),
      formulaLabel: PURIFICATION_APPROACHES[0].formulaAr,
    };
  }

  if (input.approach === 'received-profits') {
    const totalBase = round2(grossDividends + capitalGain);
    const purificationAmount = round2((impurePct / 100) * totalBase);
    return {
      grossDividends,
      totalBase,
      purificationAmount,
      netHalal: Math.max(0, round2(totalBase - purificationAmount)),
      formulaLabel: PURIFICATION_APPROACHES[1].formulaAr,
    };
  }

  const totalBase = round2(grossDividends + capitalGain);
  const purificationAmount = round2(shares * annualImpurePerShare * (holdingDays / 365));
  return {
    grossDividends,
    totalBase,
    purificationAmount,
    netHalal: Math.max(0, round2(totalBase - purificationAmount)),
    formulaLabel: PURIFICATION_APPROACHES[2].formulaAr,
  };
}

export interface ShariahStandardRow {
  id: string;
  nameAr: string;
  nameEn: string;
  subtitleAr: string;
  prohibitedRevenueMax: number;
  debtMax: number;
  prohibitedInvestmentsMax: number;
  cashMax: number;
}

export const SHARIAH_STANDARDS: readonly ShariahStandardRow[] = [
  {
    id: 'egx33',
    nameAr: 'مؤشر EGX 33 للشريعة',
    nameEn: 'EGX 33',
    subtitleAr: 'بورصة مصر',
    prohibitedRevenueMax: 10,
    debtMax: 33,
    prohibitedInvestmentsMax: 33,
    cashMax: 70,
  },
  {
    id: 'dfm',
    nameAr: 'سوق دبي المالي',
    nameEn: 'DFM',
    subtitleAr: 'سوق دبي المالي',
    prohibitedRevenueMax: 10,
    debtMax: 30,
    prohibitedInvestmentsMax: 30,
    cashMax: 70,
  },
  {
    id: 'aaoifi',
    nameAr: 'أيوفي (هيئة المحاسبة والمراجعة للمؤسسات المالية الإسلامية)',
    nameEn: 'AAOIFI',
    subtitleAr: 'معيار دولي',
    prohibitedRevenueMax: 5,
    debtMax: 30,
    prohibitedInvestmentsMax: 30,
    cashMax: 70,
  },
  {
    id: 'sp',
    nameAr: 'إس آند بي للشريعة',
    nameEn: 'S&P Shariah',
    subtitleAr: 'معيار دولي',
    prohibitedRevenueMax: 5,
    debtMax: 33,
    prohibitedInvestmentsMax: 33,
    cashMax: 70,
  },
  {
    id: 'klsi',
    nameAr: 'مؤشر كوالالمبور للشريعة',
    nameEn: 'KLSI',
    subtitleAr: 'بورصة ماليزيا',
    prohibitedRevenueMax: 20,
    debtMax: 33,
    prohibitedInvestmentsMax: 33,
    cashMax: 70,
  },
];

export const SCHOLARS_DEBT_MAX = 50;

export const CRITERION_EXPLAINERS = [
  {
    ar: 'نسبة الإيرادات المحرمة',
    en: 'Prohibited revenue',
    formula: 'الإيرادات المحرمة ÷ إجمالي الإيرادات',
  },
  {
    ar: 'نسبة القروض',
    en: 'Debt/Loans',
    formula: 'الديون الربوية ÷ إجمالي الأصول أو القيمة السوقية',
  },
  {
    ar: 'نسبة الاستثمارات المحرمة',
    en: 'Prohibited investments',
    formula: 'الاستثمارات المحرمة ÷ إجمالي الأصول',
  },
  {
    ar: 'نسبة السيولة النقدية',
    en: 'Cash/Liquidity',
    formula: 'النقد والأصول السائلة ÷ إجمالي الأصول',
  },
] as const;

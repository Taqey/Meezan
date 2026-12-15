import {
  EXPENSE_CATEGORIES,
  resolveExpenseBudgetType,
  resolveSubcategoryLabel,
  type ExpenseCategory,
} from './expense-categories';

export { EXPENSE_CATEGORIES, resolveExpenseBudgetType, resolveSubcategoryLabel, type ExpenseCategory };

export type ExpensePeriodMode = 'daily' | 'weekly' | 'monthly';

export interface ExpenseEntry {
  id: string;
  date: string; // YYYY-MM-DD
  amountEgp: number;
  category: ExpenseCategory;
  subcategory?: string;
  note: string;
}

export interface ExpenseSeriesPoint {
  key: string;
  label: string;
  totalEgp: number;
  count: number;
}

export interface ExpenseSubcategorySlice {
  id: string;
  labelAr: string;
  totalEgp: number;
  pct: number;
}

export interface ExpenseCategorySlice {
  category: ExpenseCategory;
  labelAr: string;
  color: string;
  totalEgp: number;
  pct: number;
  subcategories: ExpenseSubcategorySlice[];
}

export interface ExpenseInsight {
  id: string;
  severity: 'danger' | 'warn' | 'good' | 'tip';
  titleAr: string;
  bodyAr: string;
}

export interface ExpenseAnalyticsResult {
  periodTotalEgp: number;
  previousPeriodTotalEgp: number;
  deltaPct: number | null;
  budgetThresholdEgp: number;
  projectedMonthEgp: number;
  actualMonthEssentialsEgp: number;
  actualMonthWantsEgp: number;
  projectedMonthEssentialsEgp: number;
  projectedMonthWantsEgp: number;
  series: ExpenseSeriesPoint[];
  categories: ExpenseCategorySlice[];
  insights: ExpenseInsight[];
}

export const EXPENSES_STORAGE_KEY = 'meezan_v2_expenses';

function toIsoDate(d: Date): string {
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}-${m}-${day}`;
}

function addDays(base: Date, delta: number): Date {
  const copy = new Date(base.getFullYear(), base.getMonth(), base.getDate());
  copy.setDate(copy.getDate() + delta);
  return copy;
}

function startOfWeek(d: Date): Date {
  const copy = new Date(d.getFullYear(), d.getMonth(), d.getDate());
  const day = copy.getDay();
  const diff = (day + 1) % 7;
  copy.setDate(copy.getDate() - diff);
  return copy;
}

function fmt(n: number): string {
  return Math.round(n).toLocaleString('en-US');
}

export function createSampleExpenses(referenceDate: Date = new Date()): ExpenseEntry[] {
  const plan: Array<{
    daysAgo: number;
    amountEgp: number;
    category: ExpenseCategory;
    subcategory: string;
    note: string;
  }> = [
    { daysAgo: 0, amountEgp: 380, category: 'food', subcategory: 'supermarket', note: 'سوبر ماركت وخضار وفطار' },
    { daysAgo: 1, amountEgp: 250, category: 'transport', subcategory: 'fuel', note: 'تفويل بنزين العربية' },
    { daysAgo: 2, amountEgp: 650, category: 'food', subcategory: 'restaurants', note: 'غداء بره وقهوة' },
    { daysAgo: 3, amountEgp: 540, category: 'food', subcategory: 'meat', note: 'لحوم وفراخ للبيت' },
    { daysAgo: 4, amountEgp: 1200, category: 'bills', subcategory: 'electricity', note: 'فاتورة كهرباء وإنترنت' },
    { daysAgo: 5, amountEgp: 950, category: 'shopping', subcategory: 'clothes', note: 'هدوم ومشتريات' },
    { daysAgo: 6, amountEgp: 220, category: 'food', subcategory: 'vegetables', note: 'خضار وفاكهة طازجة' },
    { daysAgo: 7, amountEgp: 95, category: 'food', subcategory: 'bakery', note: 'عيش ومخبوزات' },
    { daysAgo: 8, amountEgp: 450, category: 'health', subcategory: 'pharmacy', note: 'صيدلية وأدوية' },
    { daysAgo: 10, amountEgp: 520, category: 'entertainment', subcategory: 'hangouts', note: 'خروجة مع الأصدقاء' },
    { daysAgo: 12, amountEgp: 140, category: 'transport', subcategory: 'public_transit', note: 'مواصلات ومترو' },
    { daysAgo: 15, amountEgp: 800, category: 'education', subcategory: 'courses', note: 'اشتراك كورس' },
    { daysAgo: 19, amountEgp: 1450, category: 'bills', subcategory: 'internet', note: 'نت وفواتير شهرية' },
    { daysAgo: 23, amountEgp: 490, category: 'food', subcategory: 'dairy', note: 'ألبان وأجبان' },
    { daysAgo: 27, amountEgp: 680, category: 'shopping', subcategory: 'shoes_bags', note: 'حذاء جديد' },
  ];

  return plan.map((p, idx) => ({
    id: `sample-${idx + 1}`,
    date: toIsoDate(addDays(referenceDate, -p.daysAgo)),
    amountEgp: p.amountEgp,
    category: p.category,
    subcategory: p.subcategory,
    note: p.note,
  }));
}

export function computeExpenseAnalytics(
  entries: ExpenseEntry[],
  mode: ExpensePeriodMode,
  monthlyBudgetEgp: number,
  referenceDate: Date = new Date()
): ExpenseAnalyticsResult {
  const safeBudget = Math.max(1000, monthlyBudgetEgp || 15000);
  const today = new Date(referenceDate.getFullYear(), referenceDate.getMonth(), referenceDate.getDate());
  const series: ExpenseSeriesPoint[] = [];

  if (mode === 'daily') {
    for (let i = 13; i >= 0; i--) {
      const d = addDays(today, -i);
      const iso = toIsoDate(d);
      const label = `${d.getDate()}/${d.getMonth() + 1}`;
      series.push({ key: iso, label, totalEgp: 0, count: 0 });
    }
    for (const e of entries) {
      const pt = series.find((s) => s.key === e.date);
      if (pt) {
        pt.totalEgp += e.amountEgp;
        pt.count += 1;
      }
    }
  } else if (mode === 'weekly') {
    const curWeekStart = startOfWeek(today);
    for (let i = 7; i >= 0; i--) {
      const ws = addDays(curWeekStart, -i * 7);
      const iso = toIsoDate(ws);
      const label = `${ws.getDate()}/${ws.getMonth() + 1}`;
      series.push({ key: iso, label, totalEgp: 0, count: 0 });
    }
    for (const e of entries) {
      const [y, m, d] = e.date.split('-').map(Number);
      if (!y || !m || !d) continue;
      const wsKey = toIsoDate(startOfWeek(new Date(y, m - 1, d)));
      const pt = series.find((s) => s.key === wsKey);
      if (pt) {
        pt.totalEgp += e.amountEgp;
        pt.count += 1;
      }
    }
  } else {
    for (let i = 5; i >= 0; i--) {
      const d = new Date(today.getFullYear(), today.getMonth() - i, 1);
      const key = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}`;
      const label = `${d.getMonth() + 1}/${String(d.getFullYear()).slice(-2)}`;
      series.push({ key, label, totalEgp: 0, count: 0 });
    }
    for (const e of entries) {
      const monthKey = e.date.slice(0, 7);
      const pt = series.find((s) => s.key === monthKey);
      if (pt) {
        pt.totalEgp += e.amountEgp;
        pt.count += 1;
      }
    }
  }

  const latest = series[series.length - 1];
  const previous = series.length >= 2 ? series[series.length - 2] : undefined;
  const periodTotalEgp = Math.round(latest?.totalEgp ?? 0);
  const previousPeriodTotalEgp = Math.round(previous?.totalEgp ?? 0);
  const deltaPct =
    previousPeriodTotalEgp > 0
      ? Math.round(((periodTotalEgp - previousPeriodTotalEgp) / previousPeriodTotalEgp) * 100)
      : null;

  const budgetThresholdEgp = Math.round(
    mode === 'daily' ? safeBudget / 30 : mode === 'weekly' ? safeBudget / 4.33 : safeBudget
  );

  const curMonthPrefix = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}`;
  const currentMonthEntries = entries.filter((e) => e.date.startsWith(curMonthPrefix));
  let actualMonthEssentialsEgp = 0;
  let actualMonthWantsEgp = 0;
  for (const e of currentMonthEntries) {
    if (resolveExpenseBudgetType(e.category, e.subcategory) === 'essential') {
      actualMonthEssentialsEgp += e.amountEgp;
    } else {
      actualMonthWantsEgp += e.amountEgp;
    }
  }
  actualMonthEssentialsEgp = Math.round(actualMonthEssentialsEgp);
  actualMonthWantsEgp = Math.round(actualMonthWantsEgp);

  const currentMonthSpend = actualMonthEssentialsEgp + actualMonthWantsEgp;
  const dayOfMonth = Math.max(1, today.getDate());
  const daysInMonth = new Date(today.getFullYear(), today.getMonth() + 1, 0).getDate();
  const scaleFactor = daysInMonth / dayOfMonth;
  const projectedMonthEgp = Math.round(currentMonthSpend * scaleFactor);
  const projectedMonthEssentialsEgp = Math.round(actualMonthEssentialsEgp * scaleFactor);
  const projectedMonthWantsEgp = Math.round(actualMonthWantsEgp * scaleFactor);

  const activeKeys = new Set(series.map((s) => s.key));
  const windowEntries = entries.filter((e) => {
    if (mode === 'daily') return activeKeys.has(e.date);
    if (mode === 'weekly') {
      const [y, m, d] = e.date.split('-').map(Number);
      if (!y || !m || !d) return false;
      return activeKeys.has(toIsoDate(startOfWeek(new Date(y, m - 1, d))));
    }
    return activeKeys.has(e.date.slice(0, 7));
  });

  const catTotals = new Map<ExpenseCategory, number>();
  const subTotals = new Map<ExpenseCategory, Map<string, number>>();
  const discretionarySubTotals = new Map<string, { labelAr: string; totalEgp: number }>();
  let totalWindowSpend = 0;

  for (const e of windowEntries) {
    catTotals.set(e.category, (catTotals.get(e.category) ?? 0) + e.amountEgp);
    totalWindowSpend += e.amountEgp;

    const subId = e.subcategory ?? '_general';
    if (!subTotals.has(e.category)) subTotals.set(e.category, new Map());
    const catMap = subTotals.get(e.category)!;
    catMap.set(subId, (catMap.get(subId) ?? 0) + e.amountEgp);

    if (resolveExpenseBudgetType(e.category, e.subcategory) === 'wants') {
      const subLabel = resolveSubcategoryLabel(e.category, e.subcategory) ?? EXPENSE_CATEGORIES[e.category].labelAr;
      const key = `${e.category}:${subId}`;
      const existing = discretionarySubTotals.get(key);
      discretionarySubTotals.set(key, {
        labelAr: subLabel,
        totalEgp: (existing?.totalEgp ?? 0) + e.amountEgp,
      });
    }
  }

  const categories: ExpenseCategorySlice[] = Array.from(catTotals.entries())
    .map(([category, totalEgp]) => {
      const catMap = subTotals.get(category) ?? new Map<string, number>();
      const subcategories: ExpenseSubcategorySlice[] = Array.from(catMap.entries())
        .map(([subId, subAmt]) => ({
          id: subId,
          labelAr:
            subId === '_general'
              ? 'مصروف عام'
              : (resolveSubcategoryLabel(category, subId) ?? EXPENSE_CATEGORIES[category].labelAr),
          totalEgp: Math.round(subAmt),
          pct: totalEgp > 0 ? Math.round((subAmt / totalEgp) * 100) : 0,
        }))
        .sort((a, b) => b.totalEgp - a.totalEgp);

      return {
        category,
        labelAr: EXPENSE_CATEGORIES[category].labelAr,
        color: EXPENSE_CATEGORIES[category].color,
        totalEgp: Math.round(totalEgp),
        pct: totalWindowSpend > 0 ? Math.round((totalEgp / totalWindowSpend) * 100) : 0,
        subcategories,
      };
    })
    .sort((a, b) => b.totalEgp - a.totalEgp);

  if (categories.length > 0 && totalWindowSpend > 0) {
    const sumPct = categories.reduce((s, c) => s + c.pct, 0);
    categories[0].pct += 100 - sumPct;
  }

  const insights: ExpenseInsight[] = [];
  if (entries.length === 0) {
    insights.push({
      id: 'empty',
      severity: 'tip',
      titleAr: 'ابدأ بتسجيل مصاريفك اليومية',
      bodyAr: 'سجّل مصاريفك بالتفصيل (خضار، لحوم، بنزين، فواتير...) وميزان هيرسم المنحنى ويظبط أرقام خطتك تلقائياً.',
    });
  } else {
    if (projectedMonthEgp > safeBudget) {
      const overPct = Math.round(((projectedMonthEgp - safeBudget) / safeBudget) * 100);
      insights.push({
        id: 'burn-danger',
        severity: 'danger',
        titleAr: `تحذير: معدل صرفك الشهري متجه لتجاوز الميزانية بـ ${overPct}%`,
        bodyAr: `بمعدل الصرف الحالي (${fmt(currentMonthSpend)} EGP حتى اليوم)، المتوقع نهاية الشهر ${fmt(projectedMonthEgp)} EGP مقابل ميزانية ${fmt(safeBudget)} EGP.`,
      });
    } else {
      insights.push({
        id: 'budget-ok',
        severity: 'good',
        titleAr: 'معدل الصرف ضمن الميزانية الآمنة',
        bodyAr: `الصرف المتوقع نهاية الشهر ${fmt(projectedMonthEgp)} EGP من أصل ميزانية ${fmt(safeBudget)} EGP — التزام ممتاز يحمي فائضك الاستثماري.`,
      });
    }

    if (deltaPct !== null && deltaPct >= 15) {
      const topCat = categories[0];
      insights.push({
        id: 'spike-warn',
        severity: 'warn',
        titleAr: `ارتفاع مفاجئ في الصرف (+${deltaPct}%) عن الفترة السابقة`,
        bodyAr: topCat
          ? `الفئة الأعلى استحواذاً هي «${topCat.labelAr}» بنسبة ${topCat.pct}% (${fmt(topCat.totalEgp)} EGP). راجعها لتفادي الضغط على السيولة.`
          : 'راجع مصاريف الفترة الحالية لتحديد سبب الزيادة.',
      });
    } else if (deltaPct !== null && deltaPct <= -10) {
      insights.push({
        id: 'drop-good',
        severity: 'good',
        titleAr: `انخفاض رائع في المصاريف (${deltaPct}%) عن الفترة السابقة`,
        bodyAr: `وفّرت ${fmt(previousPeriodTotalEgp - periodTotalEgp)} EGP مقارنة بالفترة السابقة — تقدر توجه الفرق مباشرة لصندوق الطوارئ أو محفظتك.`,
      });
    }

    const topDiscretionarySub = Array.from(discretionarySubTotals.values()).sort(
      (a, b) => b.totalEgp - a.totalEgp
    )[0];
    if (topDiscretionarySub && topDiscretionarySub.totalEgp >= 300) {
      const monthlyTrim = Math.round(topDiscretionarySub.totalEgp * 0.2);
      const r = 0.24 / 12;
      const fiveYearVal = Math.round(monthlyTrim * ((Math.pow(1 + r, 60) - 1) / r));
      insights.push({
        id: 'invest-tip',
        severity: 'tip',
        titleAr: `فرصة توفير في «${topDiscretionarySub.labelAr}»`,
        bodyAr: `خفض 20% فقط (${fmt(monthlyTrim)} EGP/فترة) واستثمارها بعائد 24% سنوياً يحقق حوالي ${fmt(fiveYearVal)} EGP خلال 5 سنوات.`,
      });
    }
  }

  return {
    periodTotalEgp,
    previousPeriodTotalEgp,
    deltaPct,
    budgetThresholdEgp,
    projectedMonthEgp,
    actualMonthEssentialsEgp,
    actualMonthWantsEgp,
    projectedMonthEssentialsEgp,
    projectedMonthWantsEgp,
    series,
    categories,
    insights,
  };
}

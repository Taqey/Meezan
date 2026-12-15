export type ExpenseCategory =
  | 'food'
  | 'transport'
  | 'bills'
  | 'shopping'
  | 'health'
  | 'entertainment'
  | 'education'
  | 'other';

export type ExpensePeriodMode = 'daily' | 'weekly' | 'monthly';

export interface ExpenseEntry {
  id: string;
  date: string; // YYYY-MM-DD
  amountEgp: number;
  category: ExpenseCategory;
  note: string;
}

export interface ExpenseSeriesPoint {
  key: string;
  label: string;
  totalEgp: number;
  count: number;
}

export interface ExpenseCategorySlice {
  category: ExpenseCategory;
  labelAr: string;
  color: string;
  totalEgp: number;
  pct: number;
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
  series: ExpenseSeriesPoint[];
  categories: ExpenseCategorySlice[];
  insights: ExpenseInsight[];
}

export const EXPENSES_STORAGE_KEY = 'meezan_v2_expenses';

export const EXPENSE_CATEGORIES: Record<
  ExpenseCategory,
  { labelAr: string; color: string; isDiscretionary: boolean }
> = {
  food: { labelAr: 'أكل ومشروبات', color: '#10b981', isDiscretionary: true },
  transport: { labelAr: 'مواصلات وبنزين', color: '#3b82f6', isDiscretionary: false },
  bills: { labelAr: 'فواتير وسكن', color: '#0ea5e9', isDiscretionary: false },
  shopping: { labelAr: 'تسوق ومشتريات', color: '#8b5cf6', isDiscretionary: true },
  health: { labelAr: 'صحة وعلاج', color: '#ef4444', isDiscretionary: false },
  entertainment: { labelAr: 'خروجات وترفيه', color: '#f59e0b', isDiscretionary: true },
  education: { labelAr: 'تعليم وتطوير', color: '#14b8a6', isDiscretionary: false },
  other: { labelAr: 'أخرى', color: '#64748b', isDiscretionary: true },
};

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
  // Saturday-start week (Egypt standard)
  const copy = new Date(d.getFullYear(), d.getMonth(), d.getDate());
  const day = copy.getDay(); // 0=Sun..6=Sat
  const diff = (day + 1) % 7;
  copy.setDate(copy.getDate() - diff);
  return copy;
}

function fmt(n: number): string {
  return Math.round(n).toLocaleString('en-US');
}

export function createSampleExpenses(referenceDate: Date = new Date()): ExpenseEntry[] {
  const plan: Array<{ daysAgo: number; amountEgp: number; category: ExpenseCategory; note: string }> = [
    { daysAgo: 0, amountEgp: 340, category: 'food', note: 'سوبر ماركت وخضار' },
    { daysAgo: 1, amountEgp: 180, category: 'transport', note: 'أوبر ومواصلات' },
    { daysAgo: 2, amountEgp: 650, category: 'entertainment', note: 'خروجة وقهوة' },
    { daysAgo: 3, amountEgp: 420, category: 'food', note: 'غداء عمل' },
    { daysAgo: 4, amountEgp: 1200, category: 'bills', note: 'فاتورة كهرباء وإنترنت' },
    { daysAgo: 5, amountEgp: 950, category: 'shopping', note: 'ملابس ومستلزمات' },
    { daysAgo: 6, amountEgp: 260, category: 'food', note: 'طلبات بيت' },
    { daysAgo: 8, amountEgp: 450, category: 'health', note: 'صيدلية وفيتامينات' },
    { daysAgo: 10, amountEgp: 520, category: 'entertainment', note: 'سينما وعشاء' },
    { daysAgo: 12, amountEgp: 310, category: 'transport', note: 'تفويل سيارة' },
    { daysAgo: 15, amountEgp: 800, category: 'education', note: 'اشتراك كورس' },
    { daysAgo: 19, amountEgp: 1450, category: 'bills', note: 'صيانة ومرافق' },
    { daysAgo: 23, amountEgp: 490, category: 'food', note: 'مشتريات أسبوعية' },
    { daysAgo: 27, amountEgp: 680, category: 'shopping', note: 'إكسسوارات' },
  ];

  return plan.map((p, idx) => ({
    id: `sample-${idx + 1}`,
    date: toIsoDate(addDays(referenceDate, -p.daysAgo)),
    amountEgp: p.amountEgp,
    category: p.category,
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

  // Current calendar month spend + burn-rate projection
  const curMonthPrefix = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}`;
  const currentMonthEntries = entries.filter((e) => e.date.startsWith(curMonthPrefix));
  const currentMonthSpend = currentMonthEntries.reduce((sum, e) => sum + e.amountEgp, 0);
  const dayOfMonth = Math.max(1, today.getDate());
  const daysInMonth = new Date(today.getFullYear(), today.getMonth() + 1, 0).getDate();
  const projectedMonthEgp = Math.round((currentMonthSpend / dayOfMonth) * daysInMonth);

  // Category breakdown across active window keys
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
  let totalWindowSpend = 0;
  for (const e of windowEntries) {
    catTotals.set(e.category, (catTotals.get(e.category) ?? 0) + e.amountEgp);
    totalWindowSpend += e.amountEgp;
  }

  const categories: ExpenseCategorySlice[] = Array.from(catTotals.entries())
    .map(([category, totalEgp]) => ({
      category,
      labelAr: EXPENSE_CATEGORIES[category].labelAr,
      color: EXPENSE_CATEGORIES[category].color,
      totalEgp: Math.round(totalEgp),
      pct: totalWindowSpend > 0 ? Math.round((totalEgp / totalWindowSpend) * 100) : 0,
    }))
    .sort((a, b) => b.totalEgp - a.totalEgp);

  // Fix rounding drift on percentages so they sum to 100 when non-empty
  if (categories.length > 0 && totalWindowSpend > 0) {
    const sumPct = categories.reduce((s, c) => s + c.pct, 0);
    categories[0].pct += 100 - sumPct;
  }

  // Smart insights, warnings, and investment suggestions
  const insights: ExpenseInsight[] = [];
  if (entries.length === 0) {
    insights.push({
      id: 'empty',
      severity: 'tip',
      titleAr: 'ابدأ بتسجيل مصاريفك اليومية',
      bodyAr: 'سجّل مصروف واحد يومياً على الأقل، وميزان هيرسم لك منحنى الصرف ويقترح عليك فرص التوفير والاستثمار.',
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

    const topDiscretionary = categories.find((c) => EXPENSE_CATEGORIES[c.category].isDiscretionary);
    if (topDiscretionary && topDiscretionary.totalEgp >= 400) {
      const monthlyTrim = Math.round(topDiscretionary.totalEgp * 0.2);
      // 5-year compounded value at 24% annual return (monthly contributions)
      const r = 0.24 / 12;
      const fiveYearVal = Math.round(monthlyTrim * ((Math.pow(1 + r, 60) - 1) / r));
      insights.push({
        id: 'invest-tip',
        severity: 'tip',
        titleAr: `فرصة توفير في «${topDiscretionary.labelAr}»`,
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
    series,
    categories,
    insights,
  };
}

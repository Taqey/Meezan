import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricExplanation, MetricKey } from '@/components/assistant/types';

function fmt(n: number): string {
  return Math.round(n).toLocaleString('en-US');
}

/** Builds live formula breakdowns and authoritative references for every key metric on /assistant. */
export function buildMetricExplanations(
  input: FinancialInput,
  plan: FinancialPlanResult,
  inflationPct: number
): Record<MetricKey, MetricExplanation> {
  const income = Math.max(1, input.monthlyIncome);
  const essentials = Math.max(0, input.monthlyEssentials);
  const installments = Math.max(0, input.monthlyInstallments);
  const wants = Math.max(0, input.monthlyWants);
  const needsTotal = essentials + installments;
  const cashSavings = Math.max(0, input.cashSavings);
  const eStar = Math.round(30 + 0.65 * plan.sScore);
  const rawBehavioralSum = input.behavioralScores
    ? input.behavioralScores.reduce((sum, v) => sum + v, 0)
    : Math.round((plan.stol / 100) * 70);

  return {
    risk_score: {
      key: 'risk_score',
      titleAr: 'درجة الشخصية المالية والمخاطرة',
      valueDisplay: `${plan.sScore}/100 (${plan.investorTypeAr})`,
      whyItMattersAr:
        'الخلط بين الرغبة النفسية في المكسب والقدرة المالية الواقعية يؤدي لخسائر عند الهبوط. ميزان يأخذ القيمة الأقل بينهما لحمايتك من التسرع أو البيع الاضطراري.',
      formulaAr: 'S_score = min(الرغبة النفسية Stol , سقف القدرة الموضوعي Cap)',
      userCalculationAr: `مجموع إجاباتك السلوكية = ${rawBehavioralSum}/70 ⇐ الرغبة النفسية (Stol) = ${plan.stol}/100. وبمراجعة الأفق الزمني والسيولة والالتزامات، سقف قدرتك الموضوعي (Cap) = ${plan.cap}/100 ⇐ الدرجة النهائية = min(${plan.stol}, ${plan.cap}) = ${plan.sScore}/100.`,
      references: [
        { label: 'CFA Institute — Risk Willingness vs Capacity', url: 'https://www.cfainstitute.org/', external: true },
        { label: 'Investopedia — Risk Tolerance Scale', url: 'https://www.investopedia.com/terms/r/risktolerance.asp', external: true },
        { label: 'أكاديمية ميزان — إدارة المخاطر', url: '/learn', external: false },
      ],
    },
    monthly_investable: {
      key: 'monthly_investable',
      titleAr: 'المبلغ الشهري المتاح للاستثمار',
      valueDisplay: `${fmt(plan.monthlyInvestableEgp)} EGP`,
      whyItMattersAr:
        'لا يُستثمر كل الفائض دفعة واحدة إذا كان صندوق الطوارئ غير مكتمل أو هناك دين بفائدة عالية؛ يتم توجيه نسبة مرحلية للطوارئ ونسبة للاستثمار حتى لا تضطر لكسر استثمارك.',
      formulaAr: 'الفائض = الدخل − (الأساسيات + الأقساط + الترفيه) × معامل مرحلة الطوارئ/الدين',
      userCalculationAr: `${fmt(income)} − (${fmt(essentials)} أساسيات + ${fmt(installments)} أقساط + ${fmt(wants)} ترفيه) = فائض شهري ${fmt(plan.monthlySurplus)} ج.م. وبعد مراعاة مرحلة الطوارئ (${plan.emergencyCoveragePct}%) وقرار الدين ⇐ المتاح للاستثمار حالياً = ${fmt(plan.monthlyInvestableEgp)} ج.م.`,
      references: [
        { label: 'Investopedia — 50/30/20 Budget Rule', url: 'https://www.investopedia.com/ask/answers/022916/what-502030-budget-rule.asp', external: true },
        { label: 'أكاديمية ميزان — التخطيط المالي', url: '/learn', external: false },
      ],
    },
    dti: {
      key: 'dti',
      titleAr: 'نسبة الأقساط للدخل (DTI)',
      valueDisplay: `${plan.dtiPct}%`,
      whyItMattersAr:
        'تُظهر مقدار التزاماتك الثابتة من دخلك الشهري. المعيار المصرفي الآمن حتى 36%، من 36% إلى 43% منطقة حذر، وفوق 43% يمثل ضغطاً مالياً يعيق الادخار.',
      formulaAr: 'DTI = (إجمالي الأقساط الشهرية ÷ صافي الدخل الشهري) × 100',
      userCalculationAr: `(${fmt(installments)} ÷ ${fmt(income)}) × 100 = ${plan.dtiPct}% (${plan.dtiStatus === 'green' ? 'نطاق آمن ≤ 36%' : plan.dtiStatus === 'yellow' ? 'نطاق حذر 36%–43%' : 'ضغط مرتفع > 43%'}).`,
      references: [
        { label: 'CFPB — Debt-to-Income Ratio Guide', url: 'https://www.consumerfinance.gov/ask-cfpb/what-is-a-debt-to-income-ratio-en-1791/', external: true },
      ],
    },
    emergency_fund: {
      key: 'emergency_fund',
      titleAr: 'صندوق الطوارئ المستهدف والفجوة',
      valueDisplay: `${fmt(plan.emergencyGapEgp)} EGP فجوة (${plan.emergencyMonths} ش)`,
      whyItMattersAr:
        'يحميك صندوق الطوارئ من بيع الأسهم أو الصناديق بخسارة عند أي ظرف طارئ. عدد الأشهر يتحدد حسب استقرار الدخل ووجود إعالة.',
      formulaAr: 'الهدف = (الأساسيات + الأقساط) × عدد أشهر الأمان | الفجوة = max(0, الهدف − السيولة الحالية)',
      userCalculationAr: `الاحتياجات الشهرية = ${fmt(needsTotal)} ج.م × ${plan.emergencyMonths} شهور = ${fmt(plan.emergencyTargetEgp)} ج.م. السيولة المتاحة لديك = ${fmt(cashSavings)} ج.م (${plan.emergencyCoveragePct}%) ⇐ الفجوة المتبقية = ${fmt(plan.emergencyGapEgp)} ج.م.`,
      references: [
        { label: 'Vanguard — Emergency Fund Guide', url: 'https://investor.vanguard.com/investor-resources-education/emergency-fund', external: true },
        { label: 'أكاديمية ميزان — صندوق الطوارئ', url: '/learn', external: false },
      ],
    },
    allocation_rule: {
      key: 'allocation_rule',
      titleAr: 'قاعدة توزيع الأصول المختارة',
      valueDisplay: plan.selectedRuleName,
      whyItMattersAr:
        'توزيع الأصول (Asset Allocation) مسؤول عن الجزء الأكبر من استقرار العائد على المدى الطويل مقارنة باختيار توقيت السوق.',
      formulaAr: 'نسبة الأسهم المبدئية E* = 30 + 0.65 × S_score ثم مطابقتها لأقرب قاعدة عالمية',
      userCalculationAr: `بدرجة مخاطرة ${plan.sScore}/100 تكون المعادلة E* = 30 + 0.65 × ${plan.sScore} = ${eStar}%، وبمقارنتها مع عمرك (${input.age} سنة) تم اختيار «${plan.selectedRuleName}» وتقسيم المحفظة إلى ${plan.buckets.map((b) => `${b.labelAr} (${b.pct}%)`).join(' + ')}.`,
      references: [
        { label: 'Bogleheads — Asset Allocation Principles', url: 'https://www.bogleheads.org/wiki/Asset_allocation', external: true },
        { label: 'Investopedia — Modern Portfolio Theory', url: 'https://www.investopedia.com/terms/m/modernportfoliotheory.asp', external: true },
      ],
    },
    real_return: {
      key: 'real_return',
      titleAr: 'العائد المتوقع الاسمي والحقيقي',
      valueDisplay: `${plan.expectedReturnNominal}% اسمي / ${plan.expectedReturnReal}% حقيقي`,
      whyItMattersAr:
        'العائد الاسمي وحده قد يخدعك إذا كان التضخم مرتفعاً؛ معادلة فيشر تحسب الزيادة الفعلية في قوتك الشرائية بعد خصم التضخم.',
      formulaAr: 'العائد الحقيقي = ((1 + العائد الاسمي) ÷ (1 + معدل التضخم)) − 1',
      userCalculationAr: `المتوسط المرجح لعوائد فئات محفظتك = ${plan.expectedReturnNominal}% سنوياً. وبمعدل تضخم مرجعي ${inflationPct}%: ((1 + ${(plan.expectedReturnNominal / 100).toFixed(3)}) ÷ (1 + ${(inflationPct / 100).toFixed(3)})) − 1 = ${plan.expectedReturnReal}% عائد حقيقي صافي.`,
      references: [
        { label: 'Investopedia — Fisher Effect Formula', url: 'https://www.investopedia.com/terms/f/fishereffect.asp', external: true },
        { label: 'Central Bank of Egypt — Inflation Data', url: 'https://www.cbe.org.eg/en/monetary-policy/inflation', external: true },
      ],
    },
    gold_hedge: {
      key: 'gold_hedge',
      titleAr: 'حصة الذهب للتحوط ضد التضخم',
      valueDisplay: `${plan.buckets.find((b) => b.key === 'gold')?.pct ?? 0}%`,
      whyItMattersAr:
        'الذهب أصل تحوطي منخفض الارتباط بالأسهم؛ وجود نسبة محدودة (5%–10%) يقلل تذبذب المحفظة وقت الأزمات دون إضعاف النمو المركب.',
      formulaAr: 'حصة الذهب = 0% (مرفوض) أو 5% (جريء) / 7.5% (متوازن) / 10% (محافظ)',
      userCalculationAr: `بناءً على تفضيلك للذهب وشخصيتك (${plan.investorTypeAr}) تم تخصيص ${plan.buckets.find((b) => b.key === 'gold')?.pct ?? 0}% للذهب.`,
      references: [
        { label: 'World Gold Council — Gold as a Strategic Asset', url: 'https://www.gold.org/goldhub/research/relevance-of-gold-as-a-strategic-asset', external: true },
      ],
    },
    fund_scoring: {
      key: 'fund_scoring',
      titleAr: 'منهجية ترتيب وترشيح الصناديق',
      valueDisplay: input.halalOnly ? 'متوافق مع الشريعة (AAOIFI)' : 'كافة الصناديق المصرية',
      whyItMattersAr:
        'لا نرتب الصناديق بعائد شهر واحد فقط حتى لا تنخدع بطفرة مؤقتة، بل ندمج أداء العام الحالي مع العائد طويل الأجل وتعديل الاستمرارية (Empirical Bayes).',
      formulaAr: 'FairScore = وزن(العائد السنوي + العائد التراكمي/3 سنوات + اتساق الأداء − تذبذب)',
      userCalculationAr: `تمت تصفية صناديق السوق المصري ${input.halalOnly ? 'لإدراج الصناديق المتوافقة مع الضوابط الشرعية فقط' : 'بشمل كل الصناديق المتاحة'}، ثم اختيار الصندوق #1 وأقوى 5 بدائل لكل فئة في خطتك.`,
      references: [
        { label: 'AAOIFI — Shariah Standards', url: 'https://aaoifi.com/', external: true },
        { label: 'Investopedia — Sharpe Ratio & Risk-Adjusted Return', url: 'https://www.investopedia.com/terms/s/sharperatio.asp', external: true },
      ],
    },
  };
}

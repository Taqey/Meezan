import type { FinancialInput } from '@/lib/finance-engine';

export const STORAGE_KEY = 'meezan_v2_profile';

export const DEFAULT_INPUT: FinancialInput = {
  age: 29,
  monthlyIncome: 25000,
  monthlyEssentials: 11000,
  monthlyInstallments: 2500,
  monthlyWants: 4500,
  cashSavings: 35000,
  highInterestDebt: 0,
  debtAprPct: 0,
  dependents: false,
  riskTolerance: 'medium',
  horizon: '3_to_5',
  experienceMode: 'hands_off',
  halalOnly: true,
  behavioralScores: [5, 5, 5, 5, 5, 5, 5],
  liquidityRisk: 'maybe',
  goldPreference: 'somewhat',
  incomeStability: 'medium',
  soleEarner: false,
  simplifiedBalancedMode: false,
};

export type BehavioralKey = 'q1' | 'q2' | 'q3' | 'q4' | 'q5' | 'q6' | 'q7';

export type QuestionId =
  | 'monthlyIncome'
  | 'monthlyEssentials'
  | 'monthlyWants'
  | 'age'
  | 'monthlyInstallments'
  | 'highInterestDebt'
  | 'debtAprPct'
  | 'cashSavings'
  | 'dependents'
  | 'incomeStability'
  | 'experienceMode'
  | BehavioralKey
  | 'liquidityRisk'
  | 'horizon'
  | 'goldPreference'
  | 'halalOnly';

export interface QuestionMeta {
  title: string;
  subtitle: string;
}

export const BEHAVIORAL_QUESTIONS: Record<
  BehavioralKey,
  {
    index: number;
    title: string;
    subtitle: string;
    options: ReadonlyArray<{ score: 0 | 5 | 10; label: string; desc: string }>;
  }
> = {
  q1: {
    index: 0,
    title: 'لو استثمرت 100 ألف جنيه وبعد شهرين السوق نزل وبقوا 82 ألف، هتعمل إيه؟',
    subtitle: 'يقيس هذا الموقف رد فعلك الفعلي وقت التراجعات الحادة.',
    options: [
      { score: 0, label: 'أبيع فوراً لتجنب خسارة أكبر', desc: 'الأمان النفسي عندي أهم من انتظار تعافي السوق.' },
      { score: 5, label: 'أنتظر حتى يعود المبلغ لرأس مالي بدون إضافة', desc: 'أتحمل الهبوط المؤقت لكن دون ضخ أموال إضافية.' },
      { score: 10, label: 'أتركه أو أزيد الشراء لأن الأسعار أرخص', desc: 'أرى التراجع فرصة استثمارية على المدى الطويل.' },
    ],
  },
  q2: {
    index: 1,
    title: 'أي مسار عائد تفضله لمبلغ لا تحتاجه خلال السنوات القادمة؟',
    subtitle: 'يحدد مدى استعدادك لمبادلة الاستقرار بعائد أعلى محتمل.',
    options: [
      { score: 0, label: 'عائد ثابت ~20% بدون أي تذبذب', desc: 'استقرار تام دون مفاجآت هبوطية.' },
      { score: 5, label: 'عائد متوقع 28% مع احتمال نزول مؤقت 10%', desc: 'توازن منطقي بين النمو والأمان.' },
      { score: 10, label: 'عائد +40% طويل الأجل حتى لو نزل 25% في النص', desc: 'أستهدف أعلى نمو مركب رغم التذبذب.' },
    ],
  },
  q3: {
    index: 2,
    title: 'ما مدى خبرتك العملية مع أدوات الادخار والاستثمار؟',
    subtitle: 'الخبرة العملية تجعلك أكثر هدوءاً عند تقلبات الأسعار.',
    options: [
      { score: 0, label: 'أول مرة — تعاملت مع البنك والشهادات فقط', desc: 'أفضل التدرج الهادئ وبداية آمنة.' },
      { score: 5, label: 'جربت الذهب أو صناديق استثمارية بسيطة', desc: 'لدي فكرة عن تحرك الأسعار صعوداً وهبوطاً.' },
      { score: 10, label: 'متمرس في البورصة أو الصناديق وتقلباتها', desc: 'معتاد على متابعة الأسواق وتقلبات الأسهم.' },
    ],
  },
  q4: {
    index: 3,
    title: 'كيف تتابع استثماراتك عادةً؟',
    subtitle: 'المتابعة اللحظية للأسعار تزيد التوتر وتؤثر على القرار.',
    options: [
      { score: 0, label: 'أتابع يومياً وأتوتر عند أي رقم أحمر', desc: 'التذبذب اليومي يسبب لي قلقاً كبيراً.' },
      { score: 5, label: 'أتابع أسبوعياً أو شهرياً بهدوء', desc: 'أراجع الأداء بشكل دوري دون انفعال.' },
      { score: 10, label: 'استثمار تلقائي طويل الأجل دون متابعة يومية', desc: 'أركز على الهدف النهائي بعد سنوات.' },
    ],
  },
  q5: {
    index: 4,
    title: 'لو تراجعت محفظتك 15% خلال عام واحد، ما قرارك الأقرب؟',
    subtitle: 'يعكس قدرتك على الالتزام بالخطة في سنوات الهبوط.',
    options: [
      { score: 0, label: 'أحوّلها لودائع أو نقدي لحماية الباقي', desc: 'لا أحتمل استمرار الخسارة الدفترية.' },
      { score: 5, label: 'أحتفظ بالمحفظة كما هي وألتزم بالخطة', desc: 'أنتظر تحسن الدورة الاقتصادية.' },
      { score: 10, label: 'ألتزم بالشراء الشهري المعتاد بسعر أقل', desc: 'الشراء المنتظم وقت الهبوط يخفض متوسط التكلفة.' },
    ],
  },
  q6: {
    index: 5,
    title: 'ما أولويتك الأساسية عند استثمار فائضك الشهري؟',
    subtitle: 'نحدد بها التوازن بين حفظ أصل المبلغ والتفوق على التضخم.',
    options: [
      { score: 0, label: 'حماية رأس المال أولاً ولو بعائد أهدأ', desc: 'عدم خسارة أصل المبلغ هو الأولوية القصوى.' },
      { score: 5, label: 'مواجهة التضخم مع حماية متوازنة', desc: 'مزيج بين العائد الثابت والأصول الحقيقية.' },
      { score: 10, label: 'تعظيم القوة الشرائية ونمو الثروة فوق التضخم', desc: 'أبحث عن عائد حقيقي قوي على المدى الطويل.' },
    ],
  },
  q7: {
    index: 6,
    title: 'إذا احتاجت خطتك لنسبة أعلى في الأسهم للوصول لهدفك، ما رأيك؟',
    subtitle: 'التوافق النفسي مع الخطة شرط الاستمرار فيها.',
    options: [
      { score: 0, label: 'لا أرتاح — أفضل أن تظل الغالبية في النقدي', desc: 'أفضل هدوء العائد الثابت والدخل المنتظم.' },
      { score: 5, label: 'مناسب بشرط وجود حصة أمان واضحة بجوارها', desc: 'نعم بنسب متوازنة وموزعة.' },
      { score: 10, label: 'موافق تماماً طالما الأفق الزمني مناسب', desc: 'أرحب بنسبة نمو أكبر لتحقيق الهدف.' },
    ],
  },
};

export const QUESTION_META: Record<QuestionId, QuestionMeta> = {
  monthlyIncome: {
    title: 'كم دخلك الشهري الصافي تقريباً؟',
    subtitle: 'اختر القيمة الأقرب أو حرّك المؤشر — بدون كتابة.',
  },
  monthlyEssentials: {
    title: 'كم مصاريفك الأساسية شهرياً؟',
    subtitle: 'الإيجار، الأكل، الفواتير، المواصلات، والالتزامات الثابتة.',
  },
  monthlyWants: {
    title: 'كم تصرف تقريباً على الترفيه والمصاريف المتغيرة؟',
    subtitle: 'الخروجات، الاشتراكات، التسوق الشخصي، والمصاريف غير الضرورية.',
  },
  age: {
    title: 'كم عمرك؟',
    subtitle: 'يساعدنا العمر في تطبيق القواعد العالمية (100/110/120 − السن) وضبط الأمان.',
  },
  monthlyInstallments: {
    title: 'هل عليك أقساط شهرية حالياً؟',
    subtitle: 'أقساط سلع، سيارة، أو تمويل شهري ملتزم بسداده.',
  },
  highInterestDebt: {
    title: 'هل عليك ديون بفائدة مرتفعة؟',
    subtitle: 'مثل بطاقات الائتمان أو القروض الاستهلاكية.',
  },
  debtAprPct: {
    title: 'كم نسبة الفائدة السنوية التقريبية على هذا الدين؟',
    subtitle: 'نقارنها بعائد الأذون المرجعي لنحدد أولوية السداد مقابل الاستثمار.',
  },
  cashSavings: {
    title: 'كم السيولة النقدية المتاحة معك حالياً للطوارئ؟',
    subtitle: 'كاش أو حساب جاري/توفير متاح للسحب الفوري.',
  },
  dependents: {
    title: 'هل تعول أسرة أو لديك التزامات إعالة؟',
    subtitle: 'إعالة أسرة ترفع صندوق الطوارئ الموصى به إلى 6 أشهر أمان.',
  },
  incomeStability: {
    title: 'ما مدى استقرار دخلك الشهري؟',
    subtitle: 'الدخل المتغير يحتاج صندوق طوارئ أكبر وسقف مخاطرة أكثر تحفظاً.',
  },
  experienceMode: {
    title: 'ما مستوى وقتك لمتابعة الاستثمار؟',
    subtitle: 'نختار لك أسلوب التوصية الأنسب لوقتك.',
  },
  q1: { title: BEHAVIORAL_QUESTIONS.q1.title, subtitle: BEHAVIORAL_QUESTIONS.q1.subtitle },
  q2: { title: BEHAVIORAL_QUESTIONS.q2.title, subtitle: BEHAVIORAL_QUESTIONS.q2.subtitle },
  q3: { title: BEHAVIORAL_QUESTIONS.q3.title, subtitle: BEHAVIORAL_QUESTIONS.q3.subtitle },
  q4: { title: BEHAVIORAL_QUESTIONS.q4.title, subtitle: BEHAVIORAL_QUESTIONS.q4.subtitle },
  q5: { title: BEHAVIORAL_QUESTIONS.q5.title, subtitle: BEHAVIORAL_QUESTIONS.q5.subtitle },
  q6: { title: BEHAVIORAL_QUESTIONS.q6.title, subtitle: BEHAVIORAL_QUESTIONS.q6.subtitle },
  q7: { title: BEHAVIORAL_QUESTIONS.q7.title, subtitle: BEHAVIORAL_QUESTIONS.q7.subtitle },
  liquidityRisk: {
    title: 'هل وارد تحتاج تسحب من هذه الفلوس فجأة خلال السنة القادمة؟',
    subtitle: 'الاحتياج المفاجئ للسيولة يفرض سقف أمان يحميك من البيع وقت الهبوط.',
  },
  horizon: {
    title: 'ما أفقك الزمني للاستثمار؟',
    subtitle: 'المدة التي لا تحتاج فيها لاسترداد أموالك المستثمرة.',
  },
  goldPreference: {
    title: 'ما موقفك من إضافة حصة ذهب للتحوط ضد التضخم؟',
    subtitle: 'يوصي مجلس الذهب العالمي بحصة 5% إلى 10% لتوازن المحفظة.',
  },
  halalOnly: {
    title: 'هل تفضل الأدوات المتوافقة مع الشريعة فقط؟',
    subtitle: 'آخر خطوة قبل بناء خطتك المالية الشخصية وفتح لوحة المساعد.',
  },
};

export interface LearnLessonItem {
  slug: string;
  trackKey: string;
  trackTitleAr: string;
  trackOrder: number;
  lessonOrder: number;
  titleAr: string;
  summaryAr: string;
  bullets: string[];
  visualKey?: 'candlestick_atlas' | 'support_resistance' | 'price_channel' | 'indicators';
  quiz: {
    question: string;
    options: string[];
    correctIndex: number;
  };
  actionRoute?: string;
  actionLabelAr?: string;
}

export const BUILTIN_LESSONS: LearnLessonItem[] = [
  {
    slug: 'inflation-and-emergency',
    trackKey: 'basics',
    trackTitleAr: 'المسار 1: أساسيات الفلوس في مصر',
    trackOrder: 1,
    lessonOrder: 1,
    titleAr: 'التضخم، صندوق الطوارئ، وأولوية الديون',
    summaryAr: 'ليه الكاش الراكد بيخسر قيمته في مصر، وإزاي تأمّن نفسك بـ 4–6 أشهر طوارئ قبل ما تستثمر.',
    bullets: [
      'التضخم معناه إن نفس المبلغ بيشتري سلع أقل كل سنة؛ لذلك الاستثمار ضرورة مش رفاهية.',
      'قبل البورصة: اقفل الديون عالية الفائدة (زي كريدت كارد بـ 30%+) لأنها أضمن عائد.',
      'صندوق الطوارئ (4–6 أشهر مصاريف) بيحميك من البيع بخسارة وقت الأزمات.',
    ],
    quiz: {
      question: 'ما هو الترتيب الصحيح قبل دخول البورصة؟',
      options: ['الدخول بكل المدخرات فوراً', 'تأمين صندوق الطوارئ وإغلاق الديون عالية الفائدة', 'البيع عند أول هبوط'],
      correctIndex: 1,
    },
    actionRoute: '/assistant',
    actionLabelAr: 'احسب صندوق طوارئك في المساعد',
  },
  {
    slug: 'stocks-funds-investing-vs-speculation',
    trackKey: 'markets',
    trackTitleAr: 'المسار 2: البورصة والصناديق والاستثمار vs المضاربة',
    trackOrder: 2,
    lessonOrder: 1,
    titleAr: 'الفرق بين الاستثمار والمضاربة — والأسهم الاستثمارية vs المضاربية',
    summaryAr: 'يعني إيه سهم وصندوق، وإزاي تفرق بين بناء الثروة طويل الأجل والمضاربة السريعة.',
    bullets: [
      'الاستثمار: شراء حصة في شركة حقيقية تنمو أرباحها لـ 3–10 سنوات (هدفها الثروة والتوزيعات).',
      'المضاربة: اقتناص حركة سعرية سريعة (من جلسة لأسابيع) وتحتاج تفرغاً ووقف خسارة صارم.',
      'السهم الاستثماري: أرباح وتدفق نقدي مستقر وديون منضبطة؛ تتعامل معه بالشراء على دفعات (DCA).',
      'السهم المضاربي: قفزات حادة بدون نتائج مالية؛ لا تحوّل صفقة مضاربة خاسرة إلى "استثمار إجباري"!',
    ],
    quiz: {
      question: 'إذا دخلت صفقة مضاربة قصيرة الأجل وهبط السهم، ما التصرف السليم؟',
      options: ['تحويلها لاستثمار طويل الأجل بدون سبب', 'الالتزام بوقف الخسارة المحدد مسبقاً', 'مضاعفة الكمية بعشوائية'],
      correctIndex: 1,
    },
    actionRoute: '/markets',
    actionLabelAr: 'تصفح الصناديق والأسهم',
  },
  {
    slug: 'shariah-and-purification',
    trackKey: 'shariah',
    trackTitleAr: 'المسار 3: الاستثمار الشرعي والتطهير',
    trackOrder: 3,
    lessonOrder: 1,
    titleAr: 'الضوابط الشرعية الأربعة وحاسبة التطهير',
    summaryAr: 'إزاي تعرف السهم المتوافق شرعياً وتحسب مبلغ التطهير من أرباحك الموزعة.',
    bullets: [
      'نقاء النشاط الأساسي للشركة (بعيداً عن البنوك الربوية والتأمين التجاري والمحرمات).',
      'ألا تتجاوز الديون الربوية أو الإيداعات الربوية 30% من القيمة السوقية/الأصول.',
      'ألا يتجاوز الإيراد الثانوي المختلط 5% من إجمالي الإيراد، مع تطهير نسبته من الأرباح.',
    ],
    quiz: {
      question: 'ما الحد الأقصى المقبول للإيراد المختلط في المعيار الشرعي؟',
      options: ['5%', '30%', '50%'],
      correctIndex: 0,
    },
    actionRoute: '/tools',
    actionLabelAr: 'جرّب حاسبة التطهير الآن',
  },
  {
    slug: 'fundamental-and-peg-ratio',
    trackKey: 'fundamental',
    trackTitleAr: 'المسار 4: التحليل الأساسي ومؤشر PEG Ratio',
    trackOrder: 4,
    lessonOrder: 1,
    titleAr: 'القيمة العادلة، P/E، P/B، و PEG Ratio',
    summaryAr: 'ليه مضاعف الربحية P/E لوحده مش كفاية، وإزاي مؤشر PEG بيكشف السهم اللي بينمو بسعر رخيص.',
    bullets: [
      'P/E = سعر السهم ÷ ربحية السهم؛ P/B يقارن السعر بالقيمة الدفترية.',
      'PEG Ratio = P/E ÷ معدل نمو الأرباح (%). لو أقل من 1، السهم غالباً رخيص مقارنة بنموه.',
      'القيمة العادلة + هامش الأمان هما بوصلة المستثمر الأساسي قبل الشراء.',
    ],
    quiz: {
      question: 'سهم مضاعف ربحيته P/E = 15 ومعدل نموه السنوي 30%، كم يساوي PEG Ratio؟',
      options: ['0.5 (جذاب مقارنة بنموه)', '2.0', '450'],
      correctIndex: 0,
    },
    actionRoute: '/markets?tab=stocks',
    actionLabelAr: 'افحص مضاعفات الأسهم المصرية',
  },
  {
    slug: 'candlesticks-23-atlas',
    trackKey: 'technical',
    trackTitleAr: 'المسار 5: التحليل الفني والشموع اليابانية والمؤشرات',
    trackOrder: 5,
    lessonOrder: 1,
    titleAr: 'أطلس الشموع اليابانية الكامل (23 نمطاً بالصور)',
    summaryAr: 'تشريح الشمعة اليابانية وكل الأنماط الصاعدة والهابطة والاستمرارية مع شروط تأكيدها.',
    bullets: [
      'الشمعة الواحدة لا تُقرأ بمعزل عن السياق: الأهم هو ظهورها عند دعم أو مقاومة واضحة.',
      'حجم التداول المرتفع (Volume) هو الختم الذي يؤكد صدق النموذج الانعكاسي.',
    ],
    visualKey: 'candlestick_atlas',
    quiz: {
      question: 'أين يكون لنموذج المطرقة (Hammer) أعلى مصداقية؟',
      options: ['في منتصف حركة عرضية عشوائية', 'عند منطقة دعم رئيسية بعد هبوط مع حجم تداول ملحوظ', 'بعد صعود حاد 50%'],
      correctIndex: 1,
    },
  },
  {
    slug: 'support-resistance-channels-indicators',
    trackKey: 'technical',
    trackTitleAr: 'المسار 5: التحليل الفني والشموع اليابانية والمؤشرات',
    trackOrder: 5,
    lessonOrder: 2,
    titleAr: 'رسم الدعم والمقاومة والقناة السعرية والمتوسطات والمؤشرات',
    summaryAr: 'إزاي ترسم الدعم والمقاومة والقناة السعرية بإيدك، وتستخدم SMA/EMA/VWAP وRSI/MACD/Volume/Bollinger/ATR.',
    bullets: [
      'الدعم والمقاومة مناطق سعرية مش خطوط رفيعة؛ والمقاومة المخترقة تتحول إلى دعم (تبادل الأدوار).',
      'المتوسطات: SMA للاتجاه الطويل (50/200)، EMA للاستجابة السريعة (9/20)، وVWAP لمتوسط سعر السيولة المؤسسية.',
      'مؤشرات الزخم والتأكيد: RSI وStochastic وMACD للزخم، Volume وOBV للسيولة، Bollinger للتذبذب، ATR لوقف الخسارة.',
    ],
    visualKey: 'support_resistance',
    quiz: {
      question: 'أي نوع من المتوسطات المتحركة يعطي وزناً أكبر للأسعار الأخيرة وأسرع استجابة؟',
      options: ['SMA البسيط', 'EMA الأسي', 'كلاهما متطابق'],
      correctIndex: 1,
    },
  },
  {
    slug: 'market-maker-and-dyor',
    trackKey: 'market-behind-scenes',
    trackTitleAr: 'المسار 6: كواليس السوق وحماية المستثمر',
    trackOrder: 6,
    lessonOrder: 1,
    titleAr: 'صانع السوق vs الميكر، التلاعب (Pump & Dump)، وقاعدة DYOR',
    summaryAr: 'إزاي تعرف علامات الميكر وتتحرك بوعي، وليه ما تصدقش أي توصية عمياء على السوشيال ميديا.',
    bullets: [
      'صانع السوق الرسمي دوره توفير السيولة وتقليل الفارق السعري؛ أما المضارب الكبير (الميكر) فيستهدف تجميع الأسهم منخفضة السيولة ثم تصريفها.',
      'مراحل التلاعب: تجميع صامت ← ضخ أحجام تداول وإشاعات ← تصريف على المندفعين في القمم (Pump & Dump).',
      'علامات الميكر: انفجار حجم التداول عند قيعان بعد هبوط طويل، أو اختراقات متكررة بذيل علوي طويل عند القمم.',
      'قاعدة الحماية (DYOR): أي حد بيشكر في سهم بحماس مبالغ فيه قد يكون بيصرف بضاعته — ادرس السهم بنفسك أولاً!',
    ],
    visualKey: 'indicators',
    quiz: {
      question: 'ما هي العلامة الأخطر لاحتمال تصريف (Dump) في سهم مضاربي؟',
      options: ['توزيع أرباح نقدية منتظمة', 'ارتفاع حاد بدون أخبار مالية مع إشاعات مكثفة وتوصيات على الجروبات', 'استقرار السعر قرب دعم سنوي'],
      correctIndex: 1,
    },
    actionRoute: '/markets?tab=stocks',
    actionLabelAr: 'افحص أي سهم بنفسك في المحطة',
  },
];

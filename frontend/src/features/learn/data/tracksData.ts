import type { AcademyTrack } from './types';

export const ACADEMY_TRACKS: readonly AcademyTrack[] = [
  {
    id: 'money-basics',
    order: 1,
    title: 'أساسيات الفلوس في مصر',
    subtitle: 'التضخم، صندوق الطوارئ، نسبة الأقساط DTI، وفخ الفايدة الثابتة وتقسيط 0%.',
    levelLabel: 'البداية',
  },
  {
    id: 'egx-intro',
    order: 2,
    title: 'البورصة، الشركات، والصناديق',
    subtitle: 'إزاي البورصة بتشتغل، أذون الخزانة بضريبة 20% مقابل الشهادات والدهب، ومصاريف السمسرة.',
    levelLabel: 'تأسيس',
  },
  {
    id: 'shariah',
    order: 3,
    title: 'الاستثمار الحلال والتطهير',
    subtitle: 'معايير EGX 33 و AAOIFI، طرق التطهير الثلاثة، والفرق بين التطهير والزكاة.',
    levelLabel: 'ضوابط شرعية',
  },
  {
    id: 'fundamental',
    order: 4,
    title: 'التحليل الأساسي والقوائم المالية',
    subtitle: 'قراءة القوائم المالية المصرية، تاريخ الاستحقاق Ex-Date، والقيمة العادلة لجراهام و PEG.',
    levelLabel: 'تحليل شركات',
  },
  {
    id: 'technical',
    order: 5,
    title: 'التحليل الفني والشموع والمؤشرات',
    subtitle: 'OHLC والشموع اليابانية، الدعوم والمقاومات، المتوسطات المتحركة، RSI، MACD، وبولينجر.',
    levelLabel: 'قراءة الشارت',
  },
  {
    id: 'psychology-markets',
    order: 6,
    title: 'نفسية المستثمر وما وراء السوق',
    subtitle: 'متوسط التكلفة DCA، إعادة التوازن، صناع السوق، فخاخ الـ Pump & Dump، وقاعدة DYOR.',
    levelLabel: 'عقلية المستثمر',
  },
];

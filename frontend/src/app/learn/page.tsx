import type { Metadata } from 'next';
import { AcademyHubView } from '@/features/learn/components/AcademyHubView';

export const metadata: Metadata = {
  title: 'أكاديمية ميزان — اتعلم الفلوس من الأول بالعامية المصرية',
  description:
    '6 مسارات عملية ودروس قصيرة بالعامية المصرية: التضخم، فخاخ القروض و APR، أذون الخزانة، البورصة المصرية، الفرز الشرعي، والتحليل الأساسي والفني.',
};

export default function LearnPage() {
  return <AcademyHubView />;
}

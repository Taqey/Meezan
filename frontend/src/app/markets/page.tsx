import type { Metadata } from 'next';
import { MarketsHubView } from '@/features/markets/components/MarketsHubView';

export const metadata: Metadata = {
  title: 'الأسواق المصرية — ميزان',
  description:
    'تابع أسهم البورصة المصرية، الفرز الشرعي بمصادره، صناديق الاستثمار، المؤشرات، وأسعار الذهب في مصر.',
};

export default function MarketsPage() {
  return <MarketsHubView />;
}

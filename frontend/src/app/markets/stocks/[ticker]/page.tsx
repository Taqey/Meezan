import type { Metadata } from 'next';
import { StockDetailView } from '@/features/markets/components/StockDetailView';

interface StockPageProps {
  params: Promise<{ ticker: string }>;
}

export async function generateMetadata({ params }: StockPageProps): Promise<Metadata> {
  const { ticker } = await params;
  const code = decodeURIComponent(ticker).toUpperCase();
  return {
    title: `${code} — تحليل السهم والقيمة العادلة | ميزان`,
    description: `السعر المباشر، الرسم البياني، القيمة العادلة، والموقف الشرعي لسهم ${code} في البورصة المصرية.`,
  };
}

export default async function StockDetailPage({ params }: StockPageProps) {
  const { ticker } = await params;
  return <StockDetailView ticker={decodeURIComponent(ticker)} />;
}

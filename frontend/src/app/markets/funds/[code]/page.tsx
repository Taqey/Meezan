import type { Metadata } from 'next';
import { FundDetailView } from '@/features/markets/components/FundDetailView';

interface FundPageProps {
  params: Promise<{ code: string }>;
}

export async function generateMetadata({ params }: FundPageProps): Promise<Metadata> {
  const { code } = await params;
  const cleanCode = decodeURIComponent(code).toUpperCase();
  return {
    title: `${cleanCode} — تفاصيل صندوق الاستثمار | ميزان`,
    description: `سعر الوثيقة، العائد السنوي، مصاريف الإدارة، حدود الاستثمار، ونشرة الاكتتاب لصندوق ${cleanCode}.`,
  };
}

export default async function FundDetailPage({ params }: FundPageProps) {
  const { code } = await params;
  return <FundDetailView code={decodeURIComponent(code)} />;
}

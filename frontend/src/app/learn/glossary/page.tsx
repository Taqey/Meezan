import type { Metadata } from 'next';
import { GlossaryView } from '@/features/learn/components/GlossaryView';

export const metadata: Metadata = {
  title: 'القاموس المالي المصري — أكاديمية ميزان',
  description:
    'شرح مبسط لكل المصطلحات المالية والاستثمارية في مصر بأمثلة رقمية بالجنيه المصري: APR، DTI، أذون الخزانة، القيمة العادلة، P/E، PEG، التطهير والزكاة.',
};

export default function GlossaryPage() {
  return <GlossaryView />;
}

import type { IconKind } from '@/components/ui/icons/iconKinds';

const ICONS: Record<string, IconKind> = {
  cash: 'cash', mm: 'mm', fi: 'fi', 'fi-egp': 'egp', 'fi-usd': 'usd', 'fi-eur': 'eur', equity: 'eq', 'eq-active': 'act', 'equity-passive': 'pas', 'eq-sector': 'sectors', 'eq-all': 'all', 'sec-financial': 'financial', 'sec-real-estate': 'real-estate',
  'sec-industrial': 'industrial', 'sec-consumer': 'consumer', 'sec-technology': 'technology', 'sec-ipo': 'ipo', balanced: 'bal', metals: 'met', gold: 'gold', silver: 'silver', capital: 'cap', 'capital-preservation': 'cap', 'real-estate': 're', sukuk: 'suk', 'money-market': 'mm', 'fixed-income': 'fi',
};

/** The icon of a fund category; a new one gets the general fund icon. */
export const fundIcon = (slug: string): IconKind => ICONS[slug] ?? 'funds';

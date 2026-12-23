import type { Lang } from '@meezan/core/contracts/common/Lang';

interface FundNode {
  slug: string;
  parent?: string;
  name: Record<Lang, string>;
  note?: Record<Lang, string>;
}

const node = (slug: string, parent: string | undefined, ar: string, en: string, noteAr?: string, noteEn?: string): FundNode => ({ slug, parent, name: { ar, en }, note: noteAr && noteEn ? { ar: noteAr, en: noteEn } : undefined });

export const fundTree: readonly FundNode[] = [
  node('cash', undefined, 'نقدية ودخل ثابت', 'Cash and fixed income', 'عائد أهدى، ومخاطرة أقل', 'Calmer returns, lower risk'),
  node('mm', 'cash', 'سوق نقد', 'Money market', 'أذون وسندات قصيرة، للفلوس اللي ممكن تحتاجها قريب', 'Short bills and bonds, for money you may need soon'),
  node('fi', 'cash', 'دخل ثابت', 'Fixed income', 'أغلبه سندات، لمدة أطول', 'Mostly bonds, for longer'),
  node('fi-egp', 'fi', 'بالجنيه', 'In pounds'), node('fi-usd', 'fi', 'بالدولار', 'In dollars'), node('fi-eur', 'fi', 'باليورو', 'In euros'),
  node('equity', undefined, 'صناديق أسهم', 'Stock funds', 'نمو أعلى، وبتطلع وتنزل', 'Higher growth, with ups and downs'),
  node('eq-active', 'equity', 'نشطة', 'Active', 'مدير بيختار الأسهم', 'A manager picks the stocks'),
  node('eq-passive', 'equity', 'سلبية', 'Passive', 'بتمشي ورا مؤشر زي EGX 30', 'Follow an index such as EGX 30'),
  node('eq-sector', 'equity', 'قطاعية', 'Sector', 'بتركّز على قطاع واحد', 'Focus on one sector'),
  node('sec-financial', 'eq-sector', 'مالي', 'Financial'), node('sec-real-estate', 'eq-sector', 'أسهم شركات عقارات', 'Property company stocks'), node('sec-industrial', 'eq-sector', 'صناعي', 'Industrial'), node('sec-consumer', 'eq-sector', 'استهلاكي', 'Consumer'), node('sec-technology', 'eq-sector', 'تكنولوجيا', 'Technology'), node('sec-ipo', 'eq-sector', 'طروحات جديدة', 'New listings'),
  node('eq-all', 'equity', 'كل صناديق الأسهم', 'All stock funds'),
  node('balanced', undefined, 'متوازنة', 'Balanced', 'أسهم ودخل ثابت مع بعض', 'Stocks and fixed income together'),
  node('metals', undefined, 'معادن', 'Metals', 'دهب وفضة من غير ما تشيلهم', 'Gold and silver without storing them'),
  node('gold', 'metals', 'دهب', 'Gold'), node('silver', 'metals', 'فضة', 'Silver'),
  node('capital', undefined, 'حماية رأس المال', 'Capital protection', 'هدفها تحافظ على المبلغ الأول', 'Aim to protect what you put in'),
  node('real-estate', undefined, 'عقارية', 'Property', 'بتشتري أمتار في عقارات أو REIT', 'Buy metres in property, or a REIT'),
  node('sukuk', undefined, 'صكوك', 'Sukuk', 'تمويل متوافق مع الشريعة بعائد دوري', 'Shariah-compliant financing with regular income'),
];

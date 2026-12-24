import type { Lang } from '@meezan/core/contracts/common/Lang';

interface FundNode {
  slug: string;
  parent?: string;
  name: Record<Lang, string>;
  note?: Record<Lang, string>;
}

const node = (slug: string, parent: string | undefined, ar: string, en: string, noteAr?: string, noteEn?: string): FundNode => ({ slug, parent, name: { ar, en }, note: noteAr && noteEn ? { ar: noteAr, en: noteEn } : undefined });

/** "EGX 35 LV" sits on "equity-passive-egx35", the slug the server uses. */
const passiveLeaf = (index: string) => `equity-passive-egx${/\d+/.exec(index)?.[0] ?? ''}`;

const FOLLOWS: Record<string, readonly string[]> = { 'EGX 30': ['CME', 'MGR'], 'EGX 33': ['BWA', 'CSF', 'KSF'], 'EGX 70': ['B70', 'K70', 'NSF', 'T70'], 'EGX 100': ['BMM'], 'EGX 35 LV': ['ALV', 'B35', 'K35'] };

/** The node of every passive fund, by its code. */
export const passiveLeaves: Record<string, string> = Object.fromEntries(Object.entries(FOLLOWS).flatMap(([index, codes]) => codes.map((code) => [code, passiveLeaf(index)])));

export const fundTree: readonly FundNode[] = [
  node('cash', undefined, 'نقدية ودخل ثابت', 'Cash and fixed income', 'عائد أهدى، ومخاطرة أقل', 'Calmer returns, lower risk'),
  node('mm', 'cash', 'سوق نقد', 'Money market', 'أذون وسندات قصيرة، للفلوس اللي ممكن تحتاجها قريب', 'Short bills and bonds, for money you may need soon'),
  node('fi', 'cash', 'دخل ثابت', 'Fixed income', 'أغلبه سندات، لمدة أطول', 'Mostly bonds, for longer'),
  node('fi-egp', 'fi', 'بالجنيه', 'In pounds'), node('fi-usd', 'fi', 'بالدولار', 'In dollars'), node('fi-eur', 'fi', 'باليورو', 'In euros'),
  node('equity', undefined, 'صناديق أسهم', 'Stock funds', 'نمو أعلى، وبتطلع وتنزل', 'Higher growth, with ups and downs'),
  node('eq-active', 'equity', 'نشطة', 'Active', 'مدير بيختار الأسهم', 'A manager picks the stocks'),
  node('equity-passive', 'equity', 'سلبية', 'Passive', 'بتشتري نفس أسهم مؤشر معيّن، من غير مدير بيختار', 'Buys the same shares as an index, with no manager picking'),
  ...Object.keys(FOLLOWS).map((name) => node(passiveLeaf(name), 'equity-passive', name, name)),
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

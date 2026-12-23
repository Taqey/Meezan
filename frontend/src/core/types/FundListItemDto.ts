export interface FundListItemDto {
  id: number;
  slug: string;
  nameAr: string;
  displayName: string;
  nameEn: string;
  code: string;
  typeNameAr: string;
  typeNameEn: string;
  typeSlug: string;
  isIslamic: boolean;
  isFeatured: boolean;
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1M?: number | null;
  return3M?: number | null;
  return6M?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  totalScore?: number | null;
  assetManagerName: string;
  assetManagerNameEn: string;
  logoUrl: string;
  localLogoPath: string;
}

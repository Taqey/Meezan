export interface IndexSummaryDto {
  code: string;
  nameAr: string;
  nameEn: string;
  value?: number | null;
  changePercent?: number | null;
  stockCount?: number;
}

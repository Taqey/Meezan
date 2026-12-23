export interface FundCategoryDto {
  slug: string;
  parent?: string;
  name: string;
  note?: string;
  count: number;
  shariahCount: number;
}

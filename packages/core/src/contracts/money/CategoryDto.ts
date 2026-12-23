export interface CategoryDto {
  id: number;
  parentId?: number;
  slug: string;
  name: string;
  isEssential: boolean;
  keywords?: string[];
}

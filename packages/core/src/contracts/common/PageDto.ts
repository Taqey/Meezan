export interface PageDto<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
}

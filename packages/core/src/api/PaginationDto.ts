export interface PaginationDto<T> {
  totalPages: number;
  totalItems: number;
  items: T[];
}

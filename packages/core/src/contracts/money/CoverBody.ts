export interface CoverBody {
  from: 'savings' | 'reserve' | 'borrow';
  sourceId?: number;
  amount: number;
}

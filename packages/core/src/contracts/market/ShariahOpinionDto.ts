import type { ShariahState } from './ShariahState';

export interface ShariahOpinionDto {
  source: string;
  state: ShariahState | 'mixed';
  note?: string;
}

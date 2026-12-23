import type { FavouriteKind } from './FavouriteKind';

export interface FavouriteDto {
  kind: FavouriteKind;
  code: string;
  name: string;
  logo?: string;
  price?: number;
  changePct?: number;
}

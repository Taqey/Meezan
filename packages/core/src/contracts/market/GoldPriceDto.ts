import type { GoldKarat } from '../money/GoldKarat';

/** A gram, without workmanship. */
export interface GoldPriceDto {
  karat: GoldKarat;
  /** What a shop asks for. */
  sell: number;
  /** What a shop pays. */
  buy?: number;
}

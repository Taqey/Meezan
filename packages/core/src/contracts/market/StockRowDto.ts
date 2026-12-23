import type { FairMethod } from './FairMethod';

/** metric is present only for sorts other than name, rise and fall. */
export interface StockRowDto {
  ticker: string;
  name: string;
  logo?: string;
  price?: number;
  changePct?: number;
  metric?: number;
  fairMethod?: FairMethod;
}

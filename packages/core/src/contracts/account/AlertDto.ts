import type { AlertRule } from './AlertRule';
import type { FavouriteKind } from './FavouriteKind';

export interface AlertDto {
  id: number;
  kind: FavouriteKind;
  code: string;
  name: string;
  rule: AlertRule;
  threshold?: number;
  isOn: boolean;
}

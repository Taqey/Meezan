import type { Instant } from '../common/Instant';

export interface SavedDecisionDto {
  id: number;
  tool: string;
  inputs: Record<string, number>;
  savedAt: Instant;
}

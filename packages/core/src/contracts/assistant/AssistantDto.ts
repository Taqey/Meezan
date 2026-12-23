import type { NextStepDto } from './NextStepDto';
import type { PathItemDto } from './PathItemDto';

export interface AssistantDto {
  step: NextStepDto;
  path: PathItemDto[];
  savingsTotal: number;
}

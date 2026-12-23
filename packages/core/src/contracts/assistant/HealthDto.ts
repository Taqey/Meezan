import type { HealthPartDto } from './HealthPartDto';

export interface HealthDto {
  score: number;
  parts: HealthPartDto[];
  lowest: HealthPartDto['code'];
}

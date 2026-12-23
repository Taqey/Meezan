export interface HealthPartDto {
  code: 'emergency' | 'debt' | 'surplus' | 'plan';
  score: number;
  outOf: number;
}

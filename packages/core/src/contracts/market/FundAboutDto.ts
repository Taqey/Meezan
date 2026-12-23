import type { FundPickDto } from '../assistant/FundPickDto';

export interface FundAboutDto {
  description?: string;
  similar: FundPickDto[];
}

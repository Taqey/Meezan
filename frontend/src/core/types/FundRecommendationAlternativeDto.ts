import type { FundListItemDto } from './FundListItemDto';

export interface FundRecommendationAlternativeDto {
  fund: FundListItemDto;
  fairScore: number;
  ytdReturnPct?: number | null;
}

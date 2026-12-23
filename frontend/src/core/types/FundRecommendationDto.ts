import type { FundListItemDto } from './FundListItemDto';
import type { FundRecommendationAlternativeDto } from './FundRecommendationAlternativeDto';

export interface FundRecommendationDto {
  bucket: string;
  fund: FundListItemDto;
  alternative?: FundListItemDto | null;
  ytdReturnPct?: number | null;
  longTermLabelAr: string;
  longTermReturnPct?: number | null;
  isNewFund: boolean;
  fairScore: number;
  altYtdReturnPct?: number | null;
  alternatives: FundRecommendationAlternativeDto[];
  reasonAr: string;
  shariahReviewNote?: string | null;
}

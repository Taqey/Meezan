import type { FundPickDto } from '../assistant/FundPickDto';
import type { FundDocumentDto } from './FundDocumentDto';
import type { FundLimitDto } from './FundLimitDto';

export interface FundAboutDto {
  /** Paragraphs with an empty line between them. */
  description?: string;
  /** Empty when nobody has checked the limits of this fund yet. */
  limits: FundLimitDto[];
  rules: string[];
  documents: FundDocumentDto[];
  similar: FundPickDto[];
}

export interface SupportMessageBody {
  topic: 'bug' | 'wrongNumber' | 'idea' | 'other';
  message: string;
  about?: string;
}

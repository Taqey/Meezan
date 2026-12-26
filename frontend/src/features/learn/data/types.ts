export type TrackId =
  | 'money-basics'
  | 'egx-intro'
  | 'shariah'
  | 'fundamental'
  | 'technical'
  | 'psychology-markets';

export type LessonVisualKey =
  | 'inflation-erosion'
  | 'emergency-ladder'
  | 'apr-trap'
  | 'tbills-vs-cd'
  | 'shariah-screen'
  | 'graham-peg'
  | 'ex-date-timeline'
  | 'candlestick-ohlc'
  | 'support-resistance'
  | 'moving-averages'
  | 'rsi-macd'
  | 'dca-rebalance';

export interface AcademyTrack {
  id: TrackId;
  order: number;
  title: string;
  subtitle: string;
  levelLabel: string;
}

export interface LessonPart {
  id: string;
  stepTitle: string;
  headline: string;
  body: string[];
  highlightLabel?: string;
  highlightValue?: string;
  showVisual?: boolean;
  isTrap?: boolean;
}

export interface QuizQuestion {
  id: string;
  question: string;
  options: [string, string, string];
  correctIndex: 0 | 1 | 2;
  explanation: string;
}

export interface AcademyLesson {
  slug: string;
  trackId: TrackId;
  order: number;
  title: string;
  summary: string;
  minutes: number;
  visualKey: LessonVisualKey;
  parts: [LessonPart, LessonPart, LessonPart];
  takeaways: string[];
  quiz: [QuizQuestion, QuizQuestion];
}

export type GlossaryCategory =
  | 'banking'
  | 'investing'
  | 'valuation'
  | 'shariah'
  | 'planning';

export interface GlossaryTerm {
  id: string;
  term: string;
  enTerm: string;
  category: GlossaryCategory;
  shortAnswer: string;
  details: string;
  egpExample: string;
  relatedTrackId: TrackId;
}

/** The 13 answers. s1 to s7 are the situations, each worth 0, 5 or 10. */
export interface AssessmentAnswers {
  /** Goal. */
  g: string;
  /** May the money be needed within a year? */
  n: 'yes' | 'may' | 'no';
  /** Horizon: 1 under 2 years, 2 two to three, 4 three to five, 7 longer. */
  h: number;
  s1: number;
  s2: number;
  s3: number;
  s4: number;
  s5: number;
  s6: number;
  s7: number;
  /** Gold in the plan. */
  gd: 'yes' | 'no';
  /** Shariah-compliant only, or everything. */
  sh: 'sh' | 'all';
  /** Follows the market themselves, or wants it ready. */
  tm: 'self' | 'off';
}

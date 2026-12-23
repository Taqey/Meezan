import type { AssessmentAnswers } from './AssessmentAnswers';

export function needsMoneySoon({ n, h }: AssessmentAnswers): boolean {
  return n !== 'no' || h < 2;
}

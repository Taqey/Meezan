/** Answer keys and values as in the prototype's IQ list. */
export interface AssessmentDto {
  answers: Record<string, string | number>;
  answered: number;
  total: number;
}

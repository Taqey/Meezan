import type { ReactNode } from 'react';
import type { BtnPhase } from '../ui/Btn';

/** Personal questions are asked in registration and changed one by one in the profile. */
export interface QuestionProps<T> {
  value: T;
  onDone(value: T): void;
  onBack(): void;
  middle?: ReactNode;
  submit?: string;
  phase?: BtnPhase;
}

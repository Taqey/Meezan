export type SubjectKind = 'stock' | 'fund';

/** A stock or a fund the user chose. */
export interface Subject {
  kind: SubjectKind;
  code: string;
  name: string;
  logo?: string;
}

export interface LegalDocumentDto {
  kind: 'terms' | 'privacy';
  version: number;
  sections: { title: string; body: string }[];
}

/** A failed answer of the mock server. */
export class MockError extends Error {
  readonly status: number;
  readonly code?: string;

  constructor(status: number, message: { ar: string; en: string }, lang: 'ar' | 'en', code?: string) {
    super(message[lang]);
    this.status = status;
    this.code = code;
  }
}

/** Status 0 means the server was not reached. */
export class ApiError extends Error {
  readonly status: number;
  readonly traceId?: string;
  readonly code?: string;

  constructor(message: string, status: number, traceId?: string, code?: string) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.traceId = traceId;
    this.code = code;
  }
}

export interface TransportRequest {
  method: 'GET' | 'POST' | 'PUT' | 'DELETE';
  /** Path and query after the base, for example "/money/expenses?page=1". */
  path: string;
  headers: Record<string, string>;
  body?: unknown;
  signal?: AbortSignal;
}

export interface TransportResponse {
  status: number;
  etag?: string;
  /** Parsed JSON, or the raw text for files. */
  body?: unknown;
}

/** Sends one request. Rejects only when the server was not reached. */
export type Transport = (request: TransportRequest) => Promise<TransportResponse>;

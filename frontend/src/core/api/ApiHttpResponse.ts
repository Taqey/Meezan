export interface ApiHttpResponse<T> {
  message: string;
  traceId: string;
  data: T | null;
}

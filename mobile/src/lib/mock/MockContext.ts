import type { Lang } from '@meezan/core/contracts/common/Lang';
import type { MockState } from './MockState';

export interface MockRequest {
  state: MockState;
  lang: Lang;
  body: unknown;
  query: URLSearchParams;
  /** Values of the :names in the route, in order. */
  params: string[];
  signedIn: boolean;
  replace(state: MockState): void;
}

export type MockHandler = (request: MockRequest) => unknown;
/** "GET /money/expenses/:id" */
export type MockRoutes = Record<string, MockHandler>;

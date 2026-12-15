import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = (__ENV.TARGET_URL || 'https://meezaan.runasp.net').replace(/\/+$/, '');
const SECRET = __ENV.LOAD_TEST_SECRET || '';

const ENDPOINTS = [
  '/api/stocks?page=1&pageSize=20',
  '/api/funds?page=1&pageSize=20',
  '/api/indices',
  '/api/market-snapshots',
];

export const options = {
  scenarios: {
    warmup: {
      executor: 'constant-vus',
      vus: 5,
      duration: '30s',
      gracefulStop: '5s',
    },
    stress_ramp: {
      executor: 'ramping-vus',
      startTime: '40s',
      startVUs: 10,
      stages: [
        { duration: '60s', target: 10 },
        { duration: '10s', target: 10 },
        { duration: '60s', target: 35 },
        { duration: '10s', target: 35 },
        { duration: '60s', target: 60 },
        { duration: '10s', target: 60 },
        { duration: '60s', target: 100 },
        { duration: '10s', target: 100 },
        { duration: '60s', target: 150 },
        { duration: '10s', target: 150 },
        { duration: '60s', target: 250 },
      ],
      gracefulRampDown: '10s',
    },
  },
  thresholds: {
    http_req_duration: ['p(95)<2000'],
    http_req_failed: ['rate<0.05'],
  },
};

export default function () {
  const path = ENDPOINTS[(__VU + __ITER) % ENDPOINTS.length];
  const headers = SECRET ? { 'X-Load-Test': SECRET } : {};
  const res = http.get(`${BASE_URL}${path}`, { headers, timeout: '15s' });

  check(res, {
    'status is 2xx': (r) => r.status >= 200 && r.status < 300,
    'not rate limited (429)': (r) => r.status !== 429,
  });

  sleep(0.05);
}

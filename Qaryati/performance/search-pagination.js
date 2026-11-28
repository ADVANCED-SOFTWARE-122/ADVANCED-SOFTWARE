
import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'https://host.docker.internal:7111';

export const options = {
  vus: 2,
  duration: '15s',
  thresholds: {
    checks: ['rate>0.95'],
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<1000'],
  },
};

export default function () {
  const scenarios = [
    '/api/v1/villages?page=1&pageSize=10',
    '/api/v1/villages?page=2&pageSize=10',
    '/api/v1/villages?search=ramallah&page=1&pageSize=10',
  ];

  const path = scenarios[(__ITER + __VU) % scenarios.length];

  const scenarioName = path.includes('search=')
  ? 'search'
  : path.includes('page=2')
    ? 'pagination-page-2'
    : 'pagination-page-1';

const response = http.get(`${BASE_URL}${path}`, {
  tags: { scenario: scenarioName },
});

  check(response, {
    'GET returns 200': (r) => r.status === 200,
    'response is JSON': (r) =>
      (r.headers['Content-Type'] || '').includes('application/json'),
  });

  sleep(1);
}

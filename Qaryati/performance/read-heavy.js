
import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://host.docker.internal:8080';
const READ_PATH = __ENV.READ_PATH;

if (!READ_PATH) {
  throw new Error('READ_PATH is required');
}

export const options = {
  stages: [
    { duration: '10s', target: 5 },
    { duration: '30s', target: 10 },
    { duration: '10s', target: 0 },
  ],
  thresholds: {
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<1000'],
    checks: ['rate>0.95'],
  },
};

export default function () {
  const response = http.get(`${BASE_URL}${READ_PATH}`);

  check(response, {
    'GET returns 200': (r) => r.status === 200,
  });

  sleep(1);
}

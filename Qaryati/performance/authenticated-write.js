
import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://127.0.0.1:8080';

const LOGIN_PATH = __ENV.LOGIN_PATH;
const WRITE_PATH = __ENV.WRITE_PATH || '/api/v1/Villages';

export const options = {
  vus: 1,
  iterations: 3,

  thresholds: {
    checks: ['rate>0.95'],
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<1000'],
  },
};

export function setup() {
  if (!LOGIN_PATH || !__ENV.TEST_EMAIL || !__ENV.TEST_PASSWORD) {
    throw new Error(
      'LOGIN_PATH, TEST_EMAIL and TEST_PASSWORD are required'
    );
  }

  const response = http.post(
    `${BASE_URL}${LOGIN_PATH}`,
    JSON.stringify({
      email: __ENV.TEST_EMAIL,
      password: __ENV.TEST_PASSWORD,
    }),
    {
      headers: {
        'Content-Type': 'application/json',
      },
      tags: { request_type: 'login' },
    }
  );

  if (response.status !== 200) {
    throw new Error(`Login failed. HTTP status: ${response.status}`);
  }

  const body = response.json();

  const token =
    body.token ||
    body.accessToken ||
    body.access_token ||
    body.data?.token ||
    body.data?.accessToken;

  if (!token) {
    throw new Error('Login succeeded but no JWT token was found');
  }

  return { token };
}

export default function (data) {
  const uniqueId = `${Date.now()}-${__VU}-${__ITER}`;

  const village = {
    name: `K6 Test Village ${uniqueId}`,
    slug: `k6-test-village-${uniqueId}`,
    governorate: 'Nablus',
    description: 'Village created by an automated k6 write test',
  };

  const response = http.post(
    `${BASE_URL}${WRITE_PATH}`,
    JSON.stringify(village),
    {
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${data.token}`,
      },
      tags: { request_type: 'authenticated-write' },
    }
  );

  check(response, {
    'Village created successfully': (r) => r.status === 201,
  });

  console.log(`Create village status: ${response.status}`);

  sleep(1);
}

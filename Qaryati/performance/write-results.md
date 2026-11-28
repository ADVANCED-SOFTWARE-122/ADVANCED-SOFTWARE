

\# Qaryati — Authenticated Write Performance Results



\## Test Environment



\- Date: November 28, 2026

\- Tool: Grafana k6 v2.4.0

\- Application: Qaryati ASP.NET Core API

\- Database: Local PostgreSQL 17 running in Docker

\- API URL: http://127.0.0.1:8080

\- Authentication: JWT Bearer token

\- User role: Editor

\- Endpoint: POST /api/v1/Villages

\- Workload: 1 virtual user, 3 write iterations



\## Test Procedure



1\. Authenticate an Editor user using POST /api/v1/auth/login.

2\. Extract the JWT access token.

3\. Send three authenticated POST requests with unique village slugs.

4\. Verify that each request returns HTTP 201 Created.



\## Test Results



| Metric | Result |

|---|---|

| Successful village creations | 3 / 3 |

| Login requests | 1 |

| Total HTTP requests | 4 |

| Failed HTTP requests | 0 |

| HTTP error rate | 0% |

| Successful checks | 100% |

| Average HTTP response time | 81.99 ms |

| p95 HTTP response time | 151.25 ms |

| Maximum HTTP response time | 154.98 ms |

| Overall HTTP throughput | 1.20 requests/sec |



\## Findings



All three authenticated village creation requests returned

HTTP 201 Created.



The test confirms that the Editor role can perform authenticated

write operations using a JWT access token.



All configured k6 thresholds passed.



The HTTP response-time metrics include both the login request

and the three village creation requests. They do not represent

write-only response times.



The workload is a small functional performance smoke test,

not a high-concurrency stress test.



\## Limitations



\- Only three villages were created.

\- The test used one virtual user.

\- The database was local and had a small dataset.

\- Read performance results were measured against shared Neon,

&#x20; so read and write response times are not directly comparable.



\## Next Steps



\- Run a larger authenticated write workload on an isolated database.

\- Collect write-only response-time measurements.

\- Document any bottlenecks and additional optimizations.




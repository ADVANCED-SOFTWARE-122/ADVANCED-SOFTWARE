\# Qaryati — Initial k6 Read Test Results



Date: 2026-11-28



\## Test Environment



\- Application: Qaryati ASP.NET Core API

\- Database: PostgreSQL (Neon, shared development database)

\- API: https://localhost:7111

\- Endpoint: GET /api/v1/villages

\- Tool: Grafana k6 v2.4.0

\- Workload: 2 virtual users, 15 seconds

\- Operation: Read-only



\## Results



| Metric | Result |

|---|---|

| Total HTTP requests | 21 |

| Successful checks | 21 / 21 (100%) |

| Failed HTTP requests | 0 (0%) |

| Average response time | 443.93 ms |

| Median response time | 363.82 ms |

| p90 response time | 447.45 ms |

| p95 response time | 464.05 ms |

| Maximum response time | 1.68 s |

| Throughput | 1.376 requests/sec |



\## Observations



\- All requests returned HTTP 200.

\- The endpoint remained available during this small read-only test.

\- One request took approximately 1.68 seconds.

\- This is an initial measurement, not a complete performance baseline.

\- Response times include communication with the remotely hosted database.

\- The workload included a one-second sleep per iteration, so throughput

&#x20; does not represent the API's maximum request capacity.



\## Remaining Work



\- Test village search, pagination, and details.

\- Perform an authenticated write scenario against an isolated test database.

\- Record a reproducible baseline and repeat it after an optimization.

\- Compare average, p95, throughput, and error rate before and after.









\## Search and Pagination — Initial Diagnostic Run



Date: 2026-11-28



\### Environment



\- API: ASP.NET Core, running locally through Visual Studio

\- Database: Shared Neon PostgreSQL

\- Tool: k6 v2.4.0

\- Load: 2 virtual users for 15 seconds

\- Endpoint: GET /api/v1/villages

\- Request types: Page 1, Page 2, Search



\### Results



| Metric | Value |

|---|---|

| Total requests | 19 |

| Successful requests | 19 (100%) |

| HTTP error rate | 0% |

| Average response time | 617.92 ms |

| Overall p95 | 1.63 s |

| Throughput | 1.21 requests/sec |



\### Response Time by Request Type



| Request Type | Average | p95 |

|---|---|---|

| Pagination Page 1 | 460.54 ms | 583.37 ms |

| Pagination Page 2 | 595.75 ms | 1.21 s |

| Search | 801.17 ms | 2.04 s |



\### Findings



All requests returned HTTP 200 and JSON responses.



The overall p95 exceeded the provisional 1000 ms target.

Search recorded the highest p95, followed by page 2.



These measurements are diagnostic only. The sample size was

small, and network latency to the shared remote database

may contribute to response times.



\### Next Steps



\- Verify that search returns the expected data.

\- Repeat measurements using an isolated database.

\- Investigate query execution and database indexes.

\- Compare results before and after a documented optimization.









\## Performance Optimization — Before vs After



Date: 2026-11-28



\### Optimization Applied



File: `src/Qaryati.Infrastructure/Repositories/VillageRepository.cs`



The village listing query was changed from:



```csharp

IQueryable<Village> query = \_context.Villages;

```



To:



```csharp

IQueryable<Village> query = \_context.Villages.AsNoTracking();

```



This disables EF Core change tracking for read-only village listing queries.



\### Test Configuration



\- API: Qaryati running locally with Visual Studio

\- Database: Shared Neon PostgreSQL

\- Endpoint: GET /api/v1/villages

\- Workload: 2 virtual users, 15 seconds

\- Tool: Grafana k6

\- Scenarios: Pagination Page 1, Pagination Page 2, Search



\### Results



| Metric | Before | After |

|---|---:|---:|

| Requests | 19 | 21 |

| Average response time | 617.92 ms | 451.40 ms |

| Overall p95 | 1.63 s | 958.14 ms |

| Search p95 | 2.04 s | 775.36 ms |

| Page 1 p95 | 583.37 ms | 385.02 ms |

| Page 2 p95 | 1.21 s | 1.42 s |

| Throughput | 1.21 req/s | 1.35 req/s |

| HTTP error rate | 0% | 0% |



\### Analysis



The average response time decreased by approximately 26.9%.

The overall p95 decreased by approximately 41.2%.



The search and first-page measurements improved, while the

second-page p95 increased.



The overall p95 met the provisional 1000 ms target after the

change, but the second-page threshold still failed.



These are observed differences from one short run before and

one short run after. The results do not establish that

AsNoTracking alone caused the improvement. Network latency

and the small sample size may have influenced the measurements.



\### Conclusion



AsNoTracking is appropriate for read-only listing queries

because EF Core does not need to track returned entities.



Further repeated measurements with an isolated database and

a representative dataset are needed to validate the impact.




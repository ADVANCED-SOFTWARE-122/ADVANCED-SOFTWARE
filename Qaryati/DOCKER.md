\# Running Qaryati with Docker



\## Prerequisites



\- Docker Desktop

\- Docker Compose



\## Local development setup



1\. Open a terminal in the `Qaryati` directory.

2\. Copy `.env.example` to `.env`.

3\. Replace the placeholder values in `.env` with your own local development secrets.

4\. Start the PostgreSQL container:



&#x20;  ```bash

&#x20;  docker compose up -d db

&#x20;  ```



5\. Apply the existing EF Core migrations to the \*\*local Docker database\*\*, not the shared Neon database.



&#x20;  From the `Qaryati` directory, generate the SQL script:



&#x20;  ```bash

&#x20;  dotnet ef migrations script --idempotent --project src/Qaryati.Infrastructure --startup-project src/Qaryati.Api --output migrations-local.sql

&#x20;  ```



&#x20;  Apply it to the local PostgreSQL container:



&#x20;  ```bash

&#x20;  docker exec -i qaryati-db psql -v ON\_ERROR\_STOP=1 -U qaryati -d qaryati < migrations-local.sql

&#x20;  ```



&#x20;  Delete the temporary SQL file afterward. Do not commit it.



6\. Build and start the API:



&#x20;  ```bash

&#x20;  docker compose up -d --build api

&#x20;  ```



7\. Open Swagger:



&#x20;  http://localhost:8080/swagger



\## Useful commands



Check running services:



```bash

docker compose ps

```



View API logs:



```bash

docker compose logs --tail=100 api

```



Stop the containers:



```bash

docker compose down

```



\*\*Note:\*\* `docker compose down` preserves the PostgreSQL volume. Avoid `docker compose down -v` unless you intentionally want to delete the local database.



\## Database environments



The Docker setup uses a local PostgreSQL database for development and testing. It does not connect to the team's shared Neon database.



Never commit `.env`, database passwords, JWT signing keys, or other secrets.


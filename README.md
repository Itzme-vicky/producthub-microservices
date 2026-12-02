# ProductHub Microservices

A small product management system built as microservices with .NET 10, YARP, SQL Server, Docker Compose and an Angular client.

## Architecture

```
Browser
   |
   v
client (Angular, served by nginx)        -> separate repository: producthub-client
   |  /api/...
   v
gateway (YARP reverse proxy)
   |-- /api/auth/**                          --> auth-api    --> AuthDb
   |-- /api/products/**, /api/categories/**  --> catalog-api --> CatalogDb

AuthDb and CatalogDb live on one SQL Server container (one volume).
```

| Service | What it does | Technology |
|---|---|---|
| `auth-api` | Users, login, creates the JWT | ASP.NET Core, EF Core, BCrypt |
| `catalog-api` | Products and categories, validates the JWT, role check (Admin writes) | ASP.NET Core, EF Core |
| `gateway` | One entry point, routes by path, CORS | YARP |
| `client` | The web screens | Angular, nginx |
| `sqlserver` | One database per service on one server | SQL Server 2022 |

## Design decisions

- One database per service. Only its owner touches it.
- No shared code between services (no project references).
- Layered services: controller, service, repository.
- JWT created by the Auth service and validated by each service with the same key, issuer and audience.
- Health endpoints: `/health/live` and `/health/ready`.
- Only the client and the gateway are published. Auth and Catalog are private on the Docker network.
- Secrets come from environment variables (`.env`), never from Git.

## Run it

Requirements: Docker Desktop.

1. Build the client image from the `producthub-client` repository:
   `docker build -t <your-dockerhub-username>/producthub-client:1.0 .`
2. Copy `.env.example` to `.env` and set a strong `SA_PASSWORD`, a `JWT_KEY` of at least 32 characters, the seed passwords and `DOCKER_USER`.
3. Start everything: `docker compose up -d --build`
4. Open http://localhost:8080 (the gateway is also on http://localhost:5100).

Demo users (local learning only): `admin` / `Admin@123` (Admin), `user` / `User@123` (User).

## Endpoints through the gateway

| Method | Path | Access |
|---|---|---|
| POST | `/api/auth/login` | Anyone |
| GET | `/api/products`, `/api/products/{id}`, `/api/categories` | Logged-in users |
| POST, PUT, DELETE | `/api/products` | Admin only |

See `requests.http` for ready-made requests.

## Project layout

```
compose.yaml  .env.example  requests.http
src/
  ProductHub.Auth.Api/      Dockerfile, appsettings.Docker.json
  ProductHub.Catalog.Api/   Dockerfile, appsettings.Docker.json
  ProductHub.Gateway/       Dockerfile, appsettings.Docker.json
```

## Roadmap

Order service with service-to-service calls, Redis cache, RabbitMQ events, Kubernetes, CI/CD.

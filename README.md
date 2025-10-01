# Enterprise Microservices E-Commerce Platform

This repository contains a production-grade reference implementation of a cloud-native e-commerce platform built with .NET 8 microservices, Clean Architecture, RabbitMQ messaging, Redis caching, and Kubernetes-ready deployment assets. The solution is intentionally opinionated to demonstrate modern enterprise practices including resiliency with Polly, distributed tracing, structured logging, containerization, and automated Azure DevOps pipelines.

## Architecture Overview

![Architecture Diagram](docs/architecture-overview.png)

> The diagram illustrates the API gateway fronting a suite of bounded-context microservices (Catalog, Basket, Order, Payment, Customer, Inventory, Notification) that communicate asynchronously via RabbitMQ while leveraging Redis for caching and SQL Server/MongoDB for persistence. Shared building blocks encapsulate event bus, telemetry, and resilience policies.

### Microservices

Each service follows Clean Architecture with four projects:

- **Domain** – Aggregates, entities, and domain events.
- **Application** – Use cases, DTOs, and interfaces.
- **Infrastructure** – Database access, external systems, repository implementations.
- **API** – ASP.NET Core minimal bootstrapping with controllers, Polly policies, health checks, and Swagger.

The following table summarizes technology choices:

| Service      | Primary Store | Notes |
|--------------|---------------|-------|
| Catalog      | MongoDB       | Product catalog with MongoDB driver repositories. |
| Order        | SQL Server    | EF Core with SQL Server and integration events for order lifecycle. |
| Payment      | External API  | HttpClient-based gateway abstraction with Polly resilience. |
| Customer     | SQL Server    | Identity data and customer profiles, EF Core repositories. |
| Basket       | Redis         | Distributed cache-backed shopping cart repository. |
| Inventory    | SQL Server    | Stock levels with EF Core and command handlers for adjustments. |
| Notification | N/A           | Dispatch abstraction for email/SMS; Serilog console sink placeholder. |

### Cross-Cutting Concerns

- **Resilience** – Shared Polly retry, circuit breaker, timeout, and fallback policies in `BuildingBlocks/Common`.
- **Messaging** – RabbitMQ-backed event bus abstraction and consumer scaffolding in `BuildingBlocks/Messaging`.
- **Caching** – Redis distributed cache registration helpers plus rate limiting via API gateway.
- **Observability** – Serilog structured logging, OpenTelemetry tracing/metrics, health checks on all services.
- **Security** – JWT authentication via API gateway, HTTPS enforcement, placeholder for Azure Key Vault secrets.

### API Gateway

The YARP-based gateway applies JWT validation, rate limiting, and route aggregation for downstream microservices. Configuration lives in `src/ApiGateway/Enterprise.ApiGateway` and can be extended to support blue/green deployments or request fan-out scenarios.

### Messaging Contracts

Integration events are defined as records inheriting from `IntegrationEvent` (e.g., `ProductCreatedDomainEvent`, `OrderCreatedIntegrationEvent`). Consumers can be registered by calling `IEventBus.Subscribe<TEvent, THandler>()` from each microservice startup.

## Running Locally

1. Ensure Docker Desktop is installed.
2. Clone the repository and navigate to the root folder.
3. Execute `docker-compose up --build` to launch all microservices plus infrastructure dependencies (RabbitMQ, Redis, MongoDB, SQL Server).
4. Access Swagger UI for each service via the mapped ports (`http://localhost:5001/swagger`, etc.) or through the API gateway at `http://localhost:8080` once configured.

> **Note:** The Dockerfiles use multi-stage builds and skip `dotnet restore/publish` failures when the .NET SDK is not present (useful for CI scaffolding). Replace the placeholder `|| true` when enabling full compilation.

## Kubernetes Deployment

The `deploy/kubernetes` folder contains environment-agnostic manifests for Deployments, Services, HPAs, Secrets, and Ingress. Apply them with:

```bash
kubectl apply -f deploy/kubernetes/catalog
kubectl apply -f deploy/kubernetes/order
kubectl apply -f deploy/kubernetes/payment
kubectl apply -f deploy/kubernetes/customer
kubectl apply -f deploy/kubernetes/basket
kubectl apply -f deploy/kubernetes/inventory
kubectl apply -f deploy/kubernetes/notification
kubectl apply -f deploy/kubernetes/gateway
```

Before deploying, update image references, secret values, and configure an NGINX ingress controller.

## CI/CD with Azure DevOps

`azure-pipelines.yml` defines a three-stage pipeline:

1. **Build** – Restores, builds, and runs unit tests with coverage collection.
2. **Containerize** – Builds and pushes Docker images for all microservices and the gateway to GHCR (or another registry).
3. **Deploy** – Applies Kubernetes manifests to the `Dev` environment using a Kubernetes service connection. Extend with approvals for staging/production and add blue/green swap steps as required.

## Testing Strategy

- **Unit Tests:** xUnit projects (add under `tests/` directory) to exercise domain and application layers.
- **Integration Tests:** Use `WebApplicationFactory` plus Testcontainers to spin up RabbitMQ/Redis/SQL Server for contract validation.
- **Code Coverage:** Enforced via Azure Pipeline threshold (80% goal).

## Database Migrations

Create EF Core migrations per service (Order, Customer, Inventory) using the Infrastructure projects. Placeholder SQL scripts can be stored under `database/migrations` to support manual rollbacks.

## Local Development Tips

- Configure `dotnet user-secrets` for sensitive settings when running locally.
- Use the RabbitMQ management UI (`http://localhost:15672`) to inspect queues and DLQs.
- Leverage Redis CLI (`docker exec -it redis redis-cli`) to inspect cached baskets.
- Enable OpenTelemetry exporters (Jaeger, Zipkin, Prometheus) by extending `BuildingBlocks` telemetry registration.

## Contributing

1. Fork the repository and create feature branches off `develop`.
2. Run tests before pushing (`dotnet test`).
3. Update documentation and diagrams in `docs/` for significant architecture changes.

## License

Distributed under the MIT License. See `LICENSE` for details.

# ChaosForge.Demo

Demo apps for the [`ChaosForge.EnumContractMapper`](https://www.nuget.org/packages/ChaosForge.EnumContractMapper) source generator, wired up with .NET Aspire.

## Projects

| Project | Description |
| --- | --- |
| `ChaosForge.Demo.AppHost` | Aspire orchestrator — spins up Postgres and the demo API. |
| `ChaosForge.EnumContractMapper.Demo` | Minimal API showcasing enum contract mapping over a Postgres-backed Orders resource. |

## Prerequisites

- .NET 10 SDK
- Docker (used by Aspire to launch Postgres)

## Running

```bash
dotnet run --project ChaosForge.Demo.AppHost
```

Aspire will:

1. Launch a Postgres 17 container on port `5433` (credentials `admin` / `admin`, database `enum_contract_mapper`).
2. Start the demo API on `http://localhost:4001` / `https://localhost:50002`.
3. Apply EF Core migrations on startup.
4. Publish the Aspire dashboard (URL printed in the console).

## API

Interactive docs (Scalar): <http://localhost:4001/scalar/v1>
OpenAPI document: <http://localhost:4001/openapi/v1.json>

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/orders` | List all orders |
| GET | `/api/orders/{id}` | Get one order |
| POST | `/api/orders` | Create an order |
| GET | `/api/enums/order-statuses` | Enumerate `OrderStatus` with descriptions |
| GET | `/api/enums/priorities` | Enumerate `Priority` with descriptions |

## Stack

- .NET 10, ASP.NET Core Minimal APIs
- `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore` (replaces Swashbuckle)
- EF Core 10 with Npgsql
- .NET Aspire 9.5

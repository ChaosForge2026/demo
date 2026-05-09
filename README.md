# ChaosForge.Demo

Demo apps for ChaosForge source generators / providers, wired up with .NET Aspire.

- [`ChaosForge.EnumContractMapper`](https://www.nuget.org/packages/ChaosForge.EnumContractMapper) — enum contract mapping source generator.
- [`ChaosForge.EtcdProvider`](https://www.nuget.org/packages/ChaosForge.EtcdProvider) — etcd-backed configuration provider with hot reload.

## Projects

| Project | Description |
| --- | --- |
| `ChaosForge.Demo.AppHost` | Aspire orchestrator — spins up Postgres, etcd, etcd-workbench, and the demo APIs. |
| `ChaosForge.EnumContractMapper.Demo` | Minimal API showcasing enum contract mapping over a Postgres-backed Orders resource. |
| `ChaosForge.EtcdProvider.Demo` | Minimal API showcasing the etcd configuration provider in JSON format with hot-reloadable `IOptionsMonitor<T>`. |

## Prerequisites

- .NET 10 SDK
- Docker (used by Aspire to launch Postgres and etcd)

## Running

```bash
dotnet run --project ChaosForge.Demo.AppHost
```

Aspire will:

1. Launch a Postgres 17 container on port `5433` (credentials `admin` / `admin`, database `enum_contract_mapper`).
2. Launch an etcd 3.5 container (`quay.io/coreos/etcd:v3.5.17`) on port `2379` (no auth).
3. Launch an [etcd-workbench](https://github.com/tzfun/etcd-workbench) UI on <http://localhost:4000> for browsing and editing keys.
4. Start the EnumContractMapper demo API on `http://localhost:4001` / `https://localhost:50002`.
5. Start the EtcdProvider demo API on `http://localhost:4002` / `https://localhost:50003`.
6. Apply EF Core migrations on startup.
7. Publish the Aspire dashboard (URL printed in the console).

## EnumContractMapper API

Interactive docs (Scalar): <http://localhost:4001/scalar/v1>
OpenAPI document: <http://localhost:4001/openapi/v1.json>

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/orders` | List all orders |
| GET | `/api/orders/{id}` | Get one order |
| POST | `/api/orders` | Create an order |
| GET | `/api/enums/order-statuses` | Enumerate `OrderStatus` with descriptions |
| GET | `/api/enums/priorities` | Enumerate `Priority` with descriptions |

## EtcdProvider API

Interactive docs (Scalar): <http://localhost:4002/scalar/v1>
OpenAPI document: <http://localhost:4002/openapi/v1.json>

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/feature-flags` | Current `FeatureFlags` options (hot-reloaded from etcd) |
| GET | `/api/pricing` | Current `Pricing` options (hot-reloaded from etcd) |
| GET | `/api/config` | Dump every key the configuration system currently sees |
| GET | `/api/etcd-info` | Endpoints / key prefix / value format the demo is using |

The provider is configured with `EtcdValueFormat.Json`, so each etcd key under `/config/` should hold a JSON document that gets merged into `IConfiguration`.

See [`ChaosForge.EtcdProvider.Demo/README.md`](ChaosForge.EtcdProvider.Demo/README.md) for the full key layout, expected JSON schema for each key, and a step-by-step walkthrough of demoing hot reload via Etcd Workbench or `etcdctl`.

## Stack

- .NET 10, ASP.NET Core Minimal APIs
- `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore` (replaces Swashbuckle)
- EF Core 10 with Npgsql
- `ChaosForge.EtcdProvider` on top of `dotnet-etcd`
- .NET Aspire 9.5

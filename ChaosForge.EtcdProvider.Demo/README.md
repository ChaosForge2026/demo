# ChaosForge.EtcdProvider.Demo

Minimal API demonstrating [`ChaosForge.EtcdProvider`](https://www.nuget.org/packages/ChaosForge.EtcdProvider) running in **JSON value format** with hot-reload via `IOptionsMonitor<T>`.

The provider is wired up in `Program.cs`:

```csharp
builder.Configuration.AddEtcd(options =>
{
    options.Endpoints = etcdEndpoints;          // default: http://localhost:2379
    options.KeyPrefix = etcdKeyPrefix;          // default: /config/
    options.ValueFormat = EtcdValueFormat.Json; // each value is a JSON document
    options.ReloadOnChange = true;              // watcher pushes updates into IConfiguration
});
```

## Running

This project is meant to be run through the Aspire AppHost (which also starts an etcd container and the etcd-workbench UI):

```bash
dotnet run --project ../ChaosForge.Demo.AppHost
```

The AppHost publishes the demo on:

- HTTP: <http://localhost:4002>
- HTTPS: <https://localhost:50003>
- **Scalar UI (recommended for testing):** <http://localhost:4002/scalar/v1>
- OpenAPI: <http://localhost:4002/openapi/v1.json>

The Aspire dashboard exposes both Scalar URLs as clickable links on the `etcd-provider-project` resource row.

## Etcd key layout

The provider is configured with `KeyPrefix = /config/` and `ValueFormat = Json`. In JSON mode:

- The provider watches every key under `/config/`.
- The **etcd key name** (after the prefix) is just an identifier — it does **not** become the configuration section name.
- The **value at each key must be a JSON object whose root properties are the section names** (`FeatureFlags`, `Pricing`, …). Those root properties get merged into `IConfiguration` exactly as if you had written them in `appsettings.json`.

So for this demo, two keys are expected:

| Etcd key | JSON root section | Bound type |
| --- | --- | --- |
| `/config/features` | `FeatureFlags` | `Options/FeatureFlagsOptions.cs` |
| `/config/pricing` | `Pricing` | `Options/PricingOptions.cs` |

> You could also collapse both sections into a single etcd key (e.g. `/config/app` containing `{ "FeatureFlags": {…}, "Pricing": {…} }`) — the provider merges every key it sees under the prefix.

### `/config/features`

```json
{
  "FeatureFlags": {
    "EnableNewCheckout": true,
    "EnableExperimentalUi": false,
    "EnableBetaApi": true
  }
}
```

| Property | Type | Notes |
| --- | --- | --- |
| `FeatureFlags.EnableNewCheckout` | `bool` | Toggles the new checkout flow |
| `FeatureFlags.EnableExperimentalUi` | `bool` | Toggles the experimental UI |
| `FeatureFlags.EnableBetaApi` | `bool` | Exposes beta endpoints |

### `/config/pricing`

```json
{
  "Pricing": {
    "Currency": "USD",
    "BasePrice": 19.99,
    "DiscountPercent": 10
  }
}
```

| Property | Type | Notes |
| --- | --- | --- |
| `Pricing.Currency` | `string` | ISO 4217 currency code (defaults to `USD`) |
| `Pricing.BasePrice` | `decimal` | Price before discount |
| `Pricing.DiscountPercent` | `decimal` | Discount as a percentage (`0` – `100`) |

> Field names are matched case-insensitively by the .NET configuration binder. Adding extra keys is harmless — the binder ignores anything it doesn't recognize.

## Putting values into etcd

### Via Etcd Workbench (UI)

1. Open <http://localhost:4000>.
2. Create a connection: host `host.docker.internal`, port `2379`, no TLS / no auth.
3. Create or edit the keys `/config/features` and `/config/pricing` with the JSON shown above.

### Via etcdctl

```bash
docker exec -it $(docker ps -qf "ancestor=quay.io/coreos/etcd:v3.5.17") \
  etcdctl put /config/features '{"FeatureFlags":{"EnableNewCheckout":true,"EnableExperimentalUi":false,"EnableBetaApi":true}}'

docker exec -it $(docker ps -qf "ancestor=quay.io/coreos/etcd:v3.5.17") \
  etcdctl put /config/pricing '{"Pricing":{"Currency":"USD","BasePrice":19.99,"DiscountPercent":10}}'
```

## API

Open the Scalar UI at <http://localhost:4002/scalar/v1> and use the "Test Request" button on each endpoint.

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/feature-flags` | Current `FeatureFlagsOptions` (live, via `IOptionsMonitor<T>`) |
| GET | `/api/pricing` | Current `PricingOptions` (live, via `IOptionsMonitor<T>`) |
| GET | `/api/config` | Dump every key currently in `IConfiguration` (etcd + appsettings, merged) |
| GET | `/api/etcd-info` | Endpoints / key prefix / value format the demo is using |

## Demoing hot reload

1. Hit `GET /api/feature-flags` in Scalar — initially returns all `false` (no etcd value yet).
2. Edit `/config/features` in Etcd Workbench (or `etcdctl put`) to set `FeatureFlags.EnableNewCheckout: true`.
3. Hit `GET /api/feature-flags` again — the new value is reflected without restarting the app.

The same flow works for `/config/pricing` → `PricingOptions`.

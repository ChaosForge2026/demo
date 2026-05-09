using ChaosForge.EtcdProvider;
using ChaosForge.EtcdProvider.Demo.Options;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var etcdEndpoints = builder.Configuration.GetSection("Etcd:Endpoints").Get<string[]>()
                    ?? new[] { "http://localhost:2379" };
var etcdKeyPrefix = builder.Configuration["Etcd:KeyPrefix"] ?? "/config/";

builder.Configuration.AddEtcd(options =>
{
    options.Endpoints = etcdEndpoints;
    options.KeyPrefix = etcdKeyPrefix;
    options.ValueFormat = EtcdValueFormat.Json;
    options.ReloadOnChange = true;
});

builder.Services.Configure<FeatureFlagsOptions>(builder.Configuration.GetSection("FeatureFlags"));
builder.Services.Configure<PricingOptions>(builder.Configuration.GetSection("Pricing"));

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

var logger = app.Logger;
logger.LogInformation("Etcd endpoints: {Endpoints}", string.Join(",", etcdEndpoints));
logger.LogInformation("Etcd key prefix: {KeyPrefix}", etcdKeyPrefix);

// --- Live config endpoints (backed by IOptionsMonitor for hot-reload) ---

app.MapGet("/api/feature-flags", (IOptionsMonitor<FeatureFlagsOptions> monitor) =>
    monitor.CurrentValue);

app.MapGet("/api/pricing", (IOptionsMonitor<PricingOptions> monitor) =>
    monitor.CurrentValue);

// Dump every key the configuration system currently sees (etcd + appsettings merged).
app.MapGet("/api/config", (IConfiguration config) =>
    config.AsEnumerable()
        .Where(kv => kv.Value is not null)
        .OrderBy(kv => kv.Key)
        .ToDictionary(kv => kv.Key, kv => kv.Value!));

// Convenience endpoint: which etcd cluster is this process pointed at?
app.MapGet("/api/etcd-info", () => new
{
    Endpoints = etcdEndpoints,
    KeyPrefix = etcdKeyPrefix,
    ValueFormat = nameof(EtcdValueFormat.Json)
});

app.Run();

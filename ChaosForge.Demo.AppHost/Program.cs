var builder = DistributedApplication.CreateBuilder(args);

// --- Infrastructure ---
var postgres = builder.AddPostgresServer();
var enumDemoDb = postgres.AddDatabase("demo", "enum_contract_mapper");

var etcd = builder.AddEtcdCluster();

// --- Services ---
builder.AddEnumContractMapperDemo(enumDemoDb);
builder.AddEtcdProviderDemo(etcd);

builder.Build().Run();

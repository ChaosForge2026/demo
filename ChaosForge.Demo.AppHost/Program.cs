var builder = DistributedApplication.CreateBuilder(args);

var postgresUser = builder.AddParameter("postgres-user", "admin");
var postgresPassword = builder.AddParameter("postgres-password", "admin", secret: true);

var postgres = builder.AddPostgres("postgres", userName: postgresUser, password: postgresPassword, port: 5433)
    .WithDataVolume();

var enumDemoDb = postgres.AddDatabase("demo", "enum_contract_mapper");

const int demoHttpPort = 4001;
const int demoHttpsPort = 50002;

builder.AddProject<Projects.ChaosForge_EnumContractMapper_Demo>("enum-contract-mapper-project")
    .WithEndpoint("http", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.Port = demoHttpPort;
    })
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.Port = demoHttpsPort;
    })                                                                                                                                                                 
    .WithUrls(ctx =>                                                                                                                                                                                           
    {                                                                                                                                                                                                        
        ctx.Urls.Add(new() { Url = $"http://localhost:{demoHttpPort}/scalar/v1", DisplayText = "Scalar Http" });
        ctx.Urls.Add(new() { Url = $"https://localhost:{demoHttpsPort}/scalar/v1", DisplayText = "Scalar Https" });                                                                                                   
    }) 
    .WithEnvironment("ASPNETCORE_URLS", string.Format("http://+:{0};https://+:{1}", demoHttpPort, demoHttpsPort))
    .WithEnvironment("ConnectionStrings__DefaultConnection", enumDemoDb)
    .WithReference(enumDemoDb)
    .WaitFor(enumDemoDb);

builder.Build().Run();

namespace Aspire.Hosting;

public static class EnumContractMapperDemoHosting
{
    private const string ResourceName = "enum-contract-mapper-project";
    private const int HttpPort = 4001;
    private const int HttpsPort = 50002;

    public static IResourceBuilder<ProjectResource> AddEnumContractMapperDemo(
        this IDistributedApplicationBuilder builder,
        IResourceBuilder<PostgresDatabaseResource> database)
    {
        return builder.AddProject<Projects.ChaosForge_EnumContractMapper_Demo>(ResourceName)
            .WithEndpoint("http", endpoint =>
            {
                endpoint.IsProxied = false;
                endpoint.Port = HttpPort;
            })
            .WithEndpoint("https", endpoint =>
            {
                endpoint.IsProxied = false;
                endpoint.Port = HttpsPort;
            })
            .WithUrls(ctx =>
            {
                ctx.Urls.Add(new() { Url = $"http://localhost:{HttpPort}/scalar/v1", DisplayText = "Scalar Http" });
                ctx.Urls.Add(new() { Url = $"https://localhost:{HttpsPort}/scalar/v1", DisplayText = "Scalar Https" });
            })
            .WithEnvironment("ASPNETCORE_URLS", string.Format("http://+:{0};https://+:{1}", HttpPort, HttpsPort))
            .WithEnvironment("ConnectionStrings__DefaultConnection", database)
            .WithReference(database)
            .WaitFor(database);
    }
}

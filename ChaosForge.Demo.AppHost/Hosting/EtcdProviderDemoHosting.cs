namespace Aspire.Hosting;

public static class EtcdProviderDemoHosting
{
    private const string ResourceName = "etcd-provider-project";
    private const int HttpPort = 4002;
    private const int HttpsPort = 50003;
    private const string KeyPrefix = "/config/";

    public static IResourceBuilder<ProjectResource> AddEtcdProviderDemo(
        this IDistributedApplicationBuilder builder,
        IResourceBuilder<ContainerResource> etcd)
    {
        return builder.AddProject<Projects.ChaosForge_EtcdProvider_Demo>(ResourceName)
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
            .WithEnvironment("Etcd__Endpoints__0", string.Format("http://localhost:{0}", EtcdHosting.ClientPort))
            .WithEnvironment("Etcd__KeyPrefix", KeyPrefix)
            .WaitFor(etcd);
    }
}

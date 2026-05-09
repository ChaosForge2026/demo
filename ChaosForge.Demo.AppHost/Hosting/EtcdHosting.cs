namespace Aspire.Hosting;

public static class EtcdHosting
{
    public const int ClientPort = 2379;

    private const string EtcdImage = "quay.io/coreos/etcd";
    private const string EtcdTag = "v3.5.17";

    private const string WorkbenchImage = "tzfun/etcd-workbench";
    private const string WorkbenchTag = "latest";
    private const int WorkbenchHostPort = 4000;
    private const int WorkbenchContainerPort = 8002;

    public static IResourceBuilder<ContainerResource> AddEtcdCluster(this IDistributedApplicationBuilder builder)
    {
        var listenUrl = string.Format("http://0.0.0.0:{0}", ClientPort);

        var etcd = builder.AddContainer("etcd", EtcdImage, EtcdTag)
            .WithEnvironment("ETCD_LISTEN_CLIENT_URLS", listenUrl)
            .WithEnvironment("ETCD_ADVERTISE_CLIENT_URLS", listenUrl)
            .WithEndpoint(targetPort: ClientPort, port: ClientPort, name: "client", scheme: "http", isProxied: false)
            .WithDockerDesktopGroup("etcd");

        builder.AddContainer("etcd-workbench", WorkbenchImage, WorkbenchTag)
            .WithEndpoint(targetPort: WorkbenchContainerPort, port: WorkbenchHostPort, name: "ui", scheme: "http", isProxied: false)
            .WithUrls(ctx =>
            {
                ctx.Urls.Add(new() { Url = string.Format("http://localhost:{0}", WorkbenchHostPort), DisplayText = "Etcd Workbench UI" });
            })
            .WithDockerDesktopGroup("etcd-workbench")
            .WaitFor(etcd);

        return etcd;
    }
}

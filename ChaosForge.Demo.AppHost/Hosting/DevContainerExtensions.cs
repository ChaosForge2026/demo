namespace Aspire.Hosting;

internal static class DevContainerExtensions
{
    private const string ComposeProject = "chaos-forge-demo-compose";

    // Stamps the standard docker-compose labels so Docker Desktop groups
    // DCP-launched containers under one project, even though `dotnet run`
    // on the AppHost orchestrates via DCP rather than docker compose.
    public static IResourceBuilder<T> WithDockerDesktopGroup<T>(
        this IResourceBuilder<T> builder, string serviceName)
        where T : ContainerResource
        => builder.WithContainerRuntimeArgs(
            "--label", $"com.docker.compose.project={ComposeProject}",
            "--label", $"com.docker.compose.service={serviceName}");
}

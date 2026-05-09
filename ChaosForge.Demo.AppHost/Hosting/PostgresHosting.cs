namespace Aspire.Hosting;

public static class PostgresHosting
{
    private const int HostPort = 5433;
    private const string ServerResourceName = "postgres";

    public static IResourceBuilder<PostgresServerResource> AddPostgresServer(this IDistributedApplicationBuilder builder)
    {
        var user = builder.AddParameter("postgres-user", "admin");
        var password = builder.AddParameter("postgres-password", "admin", secret: true);

        return builder.AddPostgres(ServerResourceName, userName: user, password: password, port: HostPort)
            .WithDataVolume()
            .WithDockerDesktopGroup("postgres");
    }
}

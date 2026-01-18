namespace TechsysLog.Control.API.Configuration;

public static class HealthCheckConfiguration
{
    public static IServiceCollection AddConfiguracaoHealthCheck(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
        .AddSqlServer(configuration.GetConnectionString("SqlServer")!)
        .AddMongoDb();
        return services;
    }
}
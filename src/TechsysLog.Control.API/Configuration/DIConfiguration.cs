using TechsysLog.Control.API.Hubs;

namespace TechsysLog.Control.API.Configuration;

public static class DIConfiguration
{
    public static IServiceCollection AddInjecaoDependencia(this IServiceCollection services, IConfiguration configuration)
    {
        InjecaoDependenciaServices(services, configuration);
        InjecaoDependenciaRepositorios(services, configuration);
        InjecaoDependenciaBancos(services, configuration);
        return services;
    }

    public static void InjecaoDependenciaServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<INotificacaoService, NotificacaoService>();
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
        services.AddHttpClient<IEnderecoService, EnderecoService>();
    }

    public static void InjecaoDependenciaRepositorios(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IEntregaRepository, EntregaRepository>();
        services.AddScoped<ILogRepository, LogRepository>();
        services.AddScoped<IIdempotenciaRepository, IdempotenciaRepository>();
    }

    public static void InjecaoDependenciaBancos(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SqlServerDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));


        services.AddSingleton<IMongoClient>(_ =>
            new MongoClient(configuration.GetConnectionString("MongoDB") ?? throw new InvalidOperationException("MongoDB connection string not found")));
        services.AddSingleton<MongoDbContext>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            var databaseName = configuration["MongoDB:DatabaseName"] ?? "TechsysLogControlDb";
            return new MongoDbContext(client, databaseName);
        });
    }
}

using TechsysLog.Control.Application.Commands.Usuario;

namespace TechsysLog.Control.API.Configuration;

public static class MediatRConfiguration
{
    public static IServiceCollection AddConfiguracaoMediatR(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CriarUsuarioCommand).Assembly));
        return services;
    }
}
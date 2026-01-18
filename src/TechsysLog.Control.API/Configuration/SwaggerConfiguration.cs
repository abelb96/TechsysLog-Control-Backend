using Microsoft.OpenApi.Models;

namespace TechsysLog.Control.API.Configuration;

public static class SwaggerConfiguration
{
    public static IServiceCollection AddConfiguracaoSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
         {
             c.SwaggerDoc("v1", new OpenApiInfo
             {
                 Title = "TechsysLog Control API",
                 Version = "v1",
                 Description = "API para controle de pedidos e entregas com notificações em tempo real"
             });

             c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
             {
                 Description = "Coloque o JWT para autorização",
                 Name = "Authorization",
                 In = ParameterLocation.Header,
                 Type = SecuritySchemeType.ApiKey,
                 Scheme = "Bearer"
             });

             c.AddSecurityRequirement(new OpenApiSecurityRequirement
             {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
             });
         });

        return services;
    }
}

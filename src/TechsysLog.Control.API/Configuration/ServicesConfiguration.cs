using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using System.Globalization;

namespace TechsysLog.Control.API.Configuration;

public static class ServicesConfiguration
{
    public static void ConfigurarServices(this WebApplicationBuilder builder)
    {
        var configuration = builder.Configuration;
        builder.Services.AddControllers();

        builder.Services.
             AddEndpointsApiExplorer()
            .AddConfiguracaoSwagger()
            .AddInjecaoDependencia(configuration)
            .AddConfiguracaoMediatR()
            .AddConfiguracaoJWT(configuration)
            .AddAuthorization()
            .AddLogging(logging =>
            {
                logging.AddDebug();
                logging.AddConsole();
            })
            .AddConfiguracaoHealthCheck(configuration)
            .AddSignalR();

        builder.WebHost.UseKestrel(options => options.AddServerHeader = false);
        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
    }
}

using TechsysLog.Control.Infrastructure.Data.MongoDB;
using TechsysLog.Control.Infrastructure.Data.SqlServer;

namespace TechsysLog.Control.API.Configuration;

public static class DBInitialConfiguration
{
    public static async Task ConfiguracaoInicialDB(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var sqlServerContext = scope.ServiceProvider.GetRequiredService<SqlServerDbContext>();
        await sqlServerContext.Database.MigrateAsync();
        var mongoContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
        await mongoContext.ConfigurarAsync();
    }
}

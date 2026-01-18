using TechsysLog.Control.API.Hubs;
using TechsysLog.Control.API.Middleware;

namespace TechsysLog.Control.API.Configuration;

public static class AppConfiguration
{
    public static WebApplication ConfigurarAPP(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Central");
            });
        }

        app.UseHttpsRedirection()
        .UseRouting()
        .UseCors(opt =>
        {
            opt.WithOrigins(app.Configuration["UrlFrontEnd"] ?? "")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
        })
        .UseAuthentication()
        .UseAuthorization()
        .UseMiddleware<ExceptionHandlingMiddleware>()
        .UseMiddleware<IdempotenciaMiddleware>()
        .UseMiddleware<LogMiddleware>()
        .UseHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapControllers();
        app.MapHub<NotificacaoHub>("/hubs/notificacoes");
        return app;
    }
}
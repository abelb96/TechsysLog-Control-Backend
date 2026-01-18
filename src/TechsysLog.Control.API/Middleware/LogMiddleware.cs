using TechsysLog.Control.Application.Commands.Log;

namespace TechsysLog.Control.API.Middleware;

public class LogMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context, IMediator mediator)
    {
        var caminho = context.Request.Path.Value ?? "";
        var metodo = context.Request.Method;

        if (metodo == "POST" || metodo == "PUT" || metodo == "PATCH" || metodo == "DELETE")
        {
            var usuarioId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var enderecoIp = context.Connection.RemoteIpAddress?.ToString();
            var agenteUsuario = context.Request.Headers.UserAgent.ToString();

            await _next(context);

            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {

                await mediator.Send(
                    new CriarLogCommand(
                    usuarioId != null ? Guid.Parse(usuarioId) : null,
                    metodo,
                    "API",
                    caminho,
                    $"Status: {context.Response.StatusCode}",
                    enderecoIp,
                    agenteUsuario));
            }
        }
        else
        {
            await _next(context);
        }
    }
}

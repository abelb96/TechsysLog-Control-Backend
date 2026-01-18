namespace TechsysLog.Control.API.Hubs;

public class NotificacaoService(IHubContext<NotificacaoHub> hubContext) : INotificacaoService
{
    private readonly IHubContext<NotificacaoHub> _hubContext = hubContext;

    public async Task NotificarUsuarioAsync(Guid usuarioId, NotificacaoDto notification) =>
        await _hubContext.Clients.Group($"Usuario_{usuarioId}").SendAsync("Notificacoes", notification);

    public async Task NotificarRoleAsync(string role, NotificacaoDto notification) =>
        await _hubContext.Clients.Group($"Role_{role}").SendAsync("Notificacoes", notification);

    public async Task NotificarRoleExcetoUsuarioAsync(string role, Guid usuarioExcecao, NotificacaoDto notification) =>
        await _hubContext.Clients.GroupExcept($"Role_{role}", NotificacaoHub.ObterConexoesUsuario(usuarioExcecao.ToString()) ?? Array.Empty<string>())
            .SendAsync("Notificacoes", notification);

    public async Task NotificarTodosAsync(NotificacaoDto notification) =>
        await _hubContext.Clients.All.SendAsync("Notificacoes", notification);
}

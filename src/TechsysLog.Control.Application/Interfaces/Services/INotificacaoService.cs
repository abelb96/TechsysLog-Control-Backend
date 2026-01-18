namespace TechsysLog.Control.Application.Interfaces.Services;

public interface INotificacaoService
{
    Task NotificarUsuarioAsync(Guid usuarioId, NotificacaoDto notificacao);
    Task NotificarRoleAsync(string papel, NotificacaoDto notificacao);
    Task NotificarRoleExcetoUsuarioAsync(string papel, Guid usuarioExcluido, NotificacaoDto notificacao);
    Task NotificarTodosAsync(NotificacaoDto notificacao);
}

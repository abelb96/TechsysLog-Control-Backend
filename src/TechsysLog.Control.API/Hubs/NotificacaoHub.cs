namespace TechsysLog.Control.API.Hubs;

[Authorize]
public class NotificacaoHub : Hub
{
    private static readonly Dictionary<string, HashSet<string>> UserConnections = new();
    private static readonly Dictionary<string, HashSet<string>> RoleConnections = new();
    private static readonly object Lock = new();

    public override async Task OnConnectedAsync()
    {
        var usuarioId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var roleUsuario = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

        if (!string.IsNullOrEmpty(usuarioId))
        {
            lock (Lock)
            {
                if (!UserConnections.ContainsKey(usuarioId))
                    UserConnections[usuarioId] = new HashSet<string>();

                UserConnections[usuarioId].Add(Context.ConnectionId);

                if (!string.IsNullOrEmpty(roleUsuario))
                {
                    if (!RoleConnections.ContainsKey(roleUsuario))
                        RoleConnections[roleUsuario] = new HashSet<string>();

                    RoleConnections[roleUsuario].Add(Context.ConnectionId);
                }
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Usuario_{usuarioId}");

            if (!string.IsNullOrEmpty(roleUsuario))
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Role_{roleUsuario}");
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var usuarioId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var roleUsuario = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

        if (!string.IsNullOrEmpty(usuarioId))
        {
            lock (Lock)
            {
                UserConnections.Remove(usuarioId);

                if (!string.IsNullOrEmpty(roleUsuario) && RoleConnections.ContainsKey(roleUsuario))
                {
                    RoleConnections[roleUsuario].Remove(Context.ConnectionId);
                    if (RoleConnections[roleUsuario].Count == 0)
                        RoleConnections.Remove(roleUsuario);
                }
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    public static IReadOnlyCollection<string>? ObterConexoesUsuario(string usuarioId)
    {
        lock (Lock)
        {
            return UserConnections.TryGetValue(usuarioId, out var connections)
            ? connections.ToList()
            : Array.Empty<string>();
        }
    }

    public static HashSet<string>? ObterConexoesUsuarioRole(string papel)
    {
        lock (Lock)
        {
            return RoleConnections.TryGetValue(papel, out var connections) ? new HashSet<string>(connections) : null;
        }
    }
}

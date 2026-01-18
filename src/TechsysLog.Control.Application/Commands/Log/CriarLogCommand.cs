namespace TechsysLog.Control.Application.Commands.Log;

public record CriarLogCommand(
    Guid? UsuarioId,
    string Acao,
    string Entidade,
    string EntidadeId,
    string? Detalhes = null,
    string? EnderecoIp = null,
    string? AgenteUsuario = null
) : IRequest;
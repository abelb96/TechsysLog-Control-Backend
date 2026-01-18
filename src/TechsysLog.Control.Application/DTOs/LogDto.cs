namespace TechsysLog.Control.Application.DTOs;

public record LogDto(
    string Id,
    Guid? UsuarioId,
    string Acao,
    string Entidade,
    string EntidadeId,
    string? Detalhes,
    DateTime DataHora,
    string? EnderecoIp
);

public record CriarLogDto(
    string Acao,
    string Entidade,
    string EntidadeId,
    string? Detalhes = null
);
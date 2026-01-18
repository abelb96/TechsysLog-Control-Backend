namespace TechsysLog.Control.Application.Queries.Log;

public record ObterLogsQuery(
    int Pagina, 
    int TamanhoPagina,
    string? Acao = null, 
    string? Entidade = null,
    Guid? UsuarioId = null,
    DateTime? DataInicio = null, 
    DateTime? DataFim = null,
    string? NumeroPedido = null) : IRequest<PaginacaoDto<LogDto>>;

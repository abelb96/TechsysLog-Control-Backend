namespace TechsysLog.Control.Application.Queries.Entrega;

public record ObterEntregasQuery(
    int Pagina, 
    int TamanhoPagina,
    string? NumeroPedido = null,
    DateTime? DataInicio = null,
    DateTime? DataFim = null) : IRequest<PaginacaoDto<EntregaDto>>;

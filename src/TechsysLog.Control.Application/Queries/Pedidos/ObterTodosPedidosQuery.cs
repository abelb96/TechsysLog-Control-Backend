namespace TechsysLog.Control.Application.Queries.Pedidos;

public record ObterTodosPedidosQuery(
    int Pagina,
    int TamanhoPagina,
    string? NumeroPedido = null,
    EStatusPedido? Status = null,
    DateTime? DataInicio = null,
    DateTime? DataFim = null,
    decimal? ValorMinimo = null,
    decimal? ValorMaximo = null,
    string? Cidade = null) : IRequest<PaginacaoDto<PedidoDto>>;

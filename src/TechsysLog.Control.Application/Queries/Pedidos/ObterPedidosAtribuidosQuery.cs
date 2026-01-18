namespace TechsysLog.Control.Application.Queries.Pedidos;

public record ObterPedidosAtribuidosQuery(
    Guid EntregadorId, 
    int Pagina, 
    int TamanhoPagina,
    string? NumeroPedido = null, 
    EStatusPedido? Status = null,
    DateTime? DataInicio = null, 
    DateTime? DataFim = null) : IRequest<PaginacaoDto<PedidoDto>>;

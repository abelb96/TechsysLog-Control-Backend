namespace TechsysLog.Control.Application.Queries.Pedidos;

public record ObterPedidosIdQuery(string PedidoId) : IRequest<PedidoDto?>;

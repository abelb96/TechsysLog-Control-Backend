namespace TechsysLog.Control.Application.Queries.Pedidos;

public record ObterPedidosPendentesQuery() : IRequest<IEnumerable<PedidoDto>>;

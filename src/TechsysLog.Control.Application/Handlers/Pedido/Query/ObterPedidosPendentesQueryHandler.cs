namespace TechsysLog.Control.Application.Handlers.Pedido.Query;

public class ObterPedidosPendentesQueryHandler(IPedidoRepository pedidoRepository) : IRequestHandler<ObterPedidosPendentesQuery, IEnumerable<PedidoDto>>
{
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;

    public async Task<IEnumerable<PedidoDto>> Handle(ObterPedidosPendentesQuery request, CancellationToken cancellationToken)
    {
        var pedidos = await _pedidoRepository.ObterPedidosPendentesAsync();
        return pedidos.Select(pedido => pedido.MapearParaDto());
    }
}

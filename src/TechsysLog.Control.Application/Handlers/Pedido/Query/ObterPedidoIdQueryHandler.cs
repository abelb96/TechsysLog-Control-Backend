namespace TechsysLog.Control.Application.Handlers.Pedido.Query;

public class ObterPedidoIdQueryHandler(IPedidoRepository pedidoRepository) : IRequestHandler<ObterPedidosIdQuery, PedidoDto?>
{
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;

    public async Task<PedidoDto?> Handle(ObterPedidosIdQuery request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(request.PedidoId);
        if (pedido == null)
            return null;

        return pedido.MapearParaDto();
    }
}

namespace TechsysLog.Control.Application.Handlers.Pedido.Query;

public class ObterPedidosAtribuidosQueryHandler(IPedidoRepository pedidoRepository) : IRequestHandler<ObterPedidosAtribuidosQuery, PaginacaoDto<PedidoDto>>
{
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;

    public async Task<PaginacaoDto<PedidoDto>> Handle(ObterPedidosAtribuidosQuery filtroQuery, CancellationToken cancellationToken)
    {
        var (itens, total) = await _pedidoRepository.ObterAtribuidosAsync(filtroQuery);
        var itensDto = itens.Select(pedido => pedido.MapearParaDto());
        var totalPaginas = (int)Math.Ceiling((double)total / filtroQuery.TamanhoPagina);
        return new PaginacaoDto<PedidoDto>(itensDto, total, totalPaginas, filtroQuery.Pagina, filtroQuery.TamanhoPagina);
    }
}

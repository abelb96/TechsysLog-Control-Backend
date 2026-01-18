namespace TechsysLog.Control.Application.Handlers.Pedido.Query;

public class ObterTodosPedidosQueryHandler(IPedidoRepository pedidoRepository) : IRequestHandler<ObterTodosPedidosQuery, PaginacaoDto<PedidoDto>>
{
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;

    public async Task<PaginacaoDto<PedidoDto>> Handle(ObterTodosPedidosQuery filtroQuery, CancellationToken cancellationToken)
    {
        var (itens, total) = await _pedidoRepository.ObterAsync(filtroQuery);
        var itensDto = itens.Select(pedido => pedido.MapearParaDto());
        var totalPaginas = (int)Math.Ceiling((double)total / filtroQuery.TamanhoPagina);
        
        return new PaginacaoDto<PedidoDto>(itensDto, total, totalPaginas, filtroQuery.Pagina, filtroQuery.TamanhoPagina);
    }
}

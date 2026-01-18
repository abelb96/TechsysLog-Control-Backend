namespace TechsysLog.Control.Application.Handlers.Entrega.Query;

public class ObterEntregasQueryHandler(IEntregaRepository entregaRepository)
    : IRequestHandler<ObterEntregasQuery, PaginacaoDto<EntregaDto>>
{
    private readonly IEntregaRepository _entregaRepository = entregaRepository;

    public async Task<PaginacaoDto<EntregaDto>> Handle(ObterEntregasQuery filtroQuery, CancellationToken cancellationToken)
    {
        var (itens, total) = await _entregaRepository.ObterTodasAsync(filtroQuery);
        var itensDto = itens.Select(entrega => entrega.MapearParaDto());
        var totalPaginas = (int)Math.Ceiling((double)total / filtroQuery.TamanhoPagina);

        return new PaginacaoDto<EntregaDto>(itensDto, total, totalPaginas, filtroQuery.Pagina, filtroQuery.TamanhoPagina);
    }
}

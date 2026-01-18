using TechsysLog.Control.Application.Queries.Log;

namespace TechsysLog.Control.Application.Handlers.Log.Query;

public class ObterLogsRecentesQueryHandler(ILogRepository logRepository) : IRequestHandler<ObterLogsQuery, PaginacaoDto<LogDto>>
{
    private readonly ILogRepository _logRepository = logRepository;

    public async Task<PaginacaoDto<LogDto>> Handle(ObterLogsQuery filtroQuery, CancellationToken cancellationToken)
    {
        var (itens, total) = await _logRepository.ObterLogsAsync(filtroQuery);

        var itensDto = itens.Select(log => log.MapearParaDto());
        var totalPaginas = (int)Math.Ceiling((double)total / filtroQuery.TamanhoPagina);

        return new PaginacaoDto<LogDto>(itensDto, total, totalPaginas, filtroQuery.Pagina, filtroQuery.TamanhoPagina);
    }
}

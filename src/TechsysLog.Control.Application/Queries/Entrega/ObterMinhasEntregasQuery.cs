namespace TechsysLog.Control.Application.Queries.Entrega;

public record ObterMinhasEntregasQuery(
        Guid EntregadorId, 
        int Pagina, 
        int TamanhoPagina,
        string? NumeroPedido = null,
        DateTime? DataInicio = null, 
        DateTime? DataFim = null) : IRequest<PaginacaoDto<EntregaDto>>;

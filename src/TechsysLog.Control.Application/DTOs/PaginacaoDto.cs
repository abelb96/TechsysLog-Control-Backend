namespace TechsysLog.Control.Application.DTOs;

public record PaginacaoDto<T>(
    IEnumerable<T> Itens,
    int TotalItens,
    int TotalPaginas,
    int PaginaAtual,
    int TamanhoPagina
);

public record FiltroPedidoDto(
    int Pagina = 1,
    int TamanhoPagina = 10,
    string? NumeroPedido = null,
    int? Status = null,
    DateTime? DataInicio = null,
    DateTime? DataFim = null,
    decimal? ValorMinimo = null,
    decimal? ValorMaximo = null,
    string? Cidade = null
);

public record FiltroLogDto(
    int Pagina = 1,
    int TamanhoPagina = 10,
    string? Acao = null,
    string? Entidade = null,
    Guid? UsuarioId = null,
    DateTime? DataInicio = null,
    DateTime? DataFim = null,
    string? NumeroPedido = null
);

public record FiltroEntregaDto(
    int Pagina = 1,
    int TamanhoPagina = 10,
    string? NumeroPedido = null,
    DateTime? DataInicio = null,
    DateTime? DataFim = null
);

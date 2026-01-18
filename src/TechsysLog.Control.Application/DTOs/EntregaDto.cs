namespace TechsysLog.Control.Application.DTOs;

public record EntregaDto(
    string Id,
    string NumeroPedido,
    DateTime DataHora
);

public record CriarEntregaDto(
    string NumeroPedido,
    DateTime DataHora
);
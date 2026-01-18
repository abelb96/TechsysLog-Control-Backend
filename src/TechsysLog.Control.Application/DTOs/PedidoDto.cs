namespace TechsysLog.Control.Application.DTOs;

public record PedidoDto(
    string Id,
    string NumeroPedido,
    string Descricao,
    decimal Valor,
    EnderecoDto EnderecoEntrega,
    Guid ClienteId,
    Guid? EntregadorId,
    EStatusPedido Status,
    DateTime CriadoEm,
    DateTime? AtribuidoEm,
    DateTime? EntregueEm,
    int Versao
);

public record CriarPedidoDto(
    string Descricao,
    decimal Valor,
    EnderecoDto EnderecoEntrega
);

public record PainelPedidosDto(
    long PedidosPendentes,
    long PedidosAtribuidos,
    long PedidosEmTransito,
    long PedidosEntregues,
    long TotalPedidos
);
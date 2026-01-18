namespace TechsysLog.Control.Application.Commands.Pedido;

public record AtribuirPedidoCommand(string PedidoId, Guid EntregadorId, int Versao) : IRequest<PedidoDto>;

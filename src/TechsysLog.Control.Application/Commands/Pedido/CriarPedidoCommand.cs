namespace TechsysLog.Control.Application.Commands.Pedido;

public record CriarPedidoCommand(CriarPedidoDto PedidoDto, Guid ClienteId) : IRequest<PedidoDto>;

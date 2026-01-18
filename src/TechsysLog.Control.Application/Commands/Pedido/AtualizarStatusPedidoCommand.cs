namespace TechsysLog.Control.Application.Commands.Pedido;

public record AtualizarStatusPedidoCommand(string PedidoId, EStatusPedido NovoStatus, Guid UsuarioId) : IRequest<PedidoDto>;

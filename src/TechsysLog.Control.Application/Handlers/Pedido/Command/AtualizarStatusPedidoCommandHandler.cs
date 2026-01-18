namespace TechsysLog.Control.Application.Handlers.Pedido.Command;

public class AtualizarStatusPedidoCommandHandler(
    IMediator meditor,
    IPedidoRepository pedidoRepository,
    IEntregaRepository entregaRepository,
    INotificacaoService notificacaoService) : IRequestHandler<AtualizarStatusPedidoCommand, PedidoDto>
{
    private readonly IMediator _mediator = meditor;
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;
    private readonly IEntregaRepository _entregaRepository = entregaRepository;
    private readonly INotificacaoService _notificacaoService = notificacaoService;

    public async Task<PedidoDto> Handle(AtualizarStatusPedidoCommand command, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(command.PedidoId);
        if (pedido == null)
            throw new InvalidOperationException("Pedido não encontrado");

        var statusAntigo = pedido.Status.ObterDescricao();

        AlterarStatusPedido(ref pedido, command);
        await _pedidoRepository.AtualizarStatusAsync(pedido);

        if (pedido.Status == EStatusPedido.Entregue)
            await CriarEntrega(pedido);

        await CriarLogAtualizacaoStatus(command, pedido, statusAntigo);

        await Notificar(pedido, command, statusAntigo);

        return pedido.MapearParaDto();
    }

    private static void AlterarStatusPedido(ref Domain.Entities.Pedido pedido, AtualizarStatusPedidoCommand command)
    {
        switch (command.NovoStatus)
        {
            case EStatusPedido.EmTransito:
                pedido.IniciarTransito();
                break;
            case EStatusPedido.Entregue:
                pedido.MarcarComoEntregue();
                break;
            default:
                throw new InvalidOperationException($"Transição de status inválida para {command.NovoStatus.ObterDescricao()}");
        }
    }

    private async Task CriarEntrega(Domain.Entities.Pedido pedido) 
        => await _entregaRepository.AddAsync(new(pedido.NumeroPedido, pedido.EntregadorId ?? new(), pedido.EntregueEm ?? new()));

    private async Task CriarLogAtualizacaoStatus(AtualizarStatusPedidoCommand command, Domain.Entities.Pedido pedido, string statusAntigo)
    {
        await _mediator.Send(new CriarLogCommand(
            command.UsuarioId, "Atualização de status", "Pedido", pedido.Id,
            $"Status do pedido {pedido.NumeroPedido} alterado de {statusAntigo} para {command.NovoStatus.ObterDescricao()}"
            ));
    }

    private async Task Notificar(Domain.Entities.Pedido pedido, AtualizarStatusPedidoCommand command, string statusAntigo)
    {
        var mensagemStatus = command.NovoStatus switch
        {
            EStatusPedido.EmTransito => "está a caminho",
            EStatusPedido.Entregue => "foi entregue",
            _ => "teve seu status atualizado"
        };

        await NotificarClienteEnvolvido(pedido, mensagemStatus);
        await NotificarAdministradores(pedido, command, statusAntigo);
    }

    private async Task NotificarClienteEnvolvido(Domain.Entities.Pedido pedido, string mensagemStatus)
    {
        var notificacaoCliente = new NotificacaoDto(
            ETipoNotificacaoPedido.StatusPedidoAlterado,
            ETipoNotificacaoPedido.StatusPedidoAlterado.ObterDescricao(),
            $"Seu pedido #{pedido.NumeroPedido} {mensagemStatus}",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido, Status = pedido.Status.ObterDescricao() },
            DateTime.UtcNow
        );

        await _notificacaoService.NotificarUsuarioAsync(pedido.ClienteId, notificacaoCliente);
    }

    private async Task NotificarAdministradores(Domain.Entities.Pedido pedido, AtualizarStatusPedidoCommand command, string statusAntigo)
    {
        var notificacaoAdmin = new NotificacaoDto(
            ETipoNotificacaoPedido.StatusPedidoAlterado,
            ETipoNotificacaoPedido.StatusPedidoAlterado.ObterDescricao(),
            $"Pedido #{pedido.NumeroPedido} - {statusAntigo} → {command.NovoStatus}",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido, StatusAntigo = statusAntigo, NovoStatus = command.NovoStatus.ObterDescricao() },
            DateTime.UtcNow
        );

        await _notificacaoService.NotificarRoleAsync("Administrador", notificacaoAdmin);
    }
}

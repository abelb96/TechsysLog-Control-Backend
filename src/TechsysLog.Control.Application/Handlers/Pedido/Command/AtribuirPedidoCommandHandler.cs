namespace TechsysLog.Control.Application.Handlers.Pedido.Command;

public class AtribuirPedidoCommandHandler(
    IMediator mediator,
    IPedidoRepository pedidoRepository,
    IUsuarioRepository usuarioRepository,
    INotificacaoService notificacaoService) : IRequestHandler<AtribuirPedidoCommand, PedidoDto>
{
    private readonly IMediator _mediator = mediator;
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly INotificacaoService _notificacaoService = notificacaoService;

    public async Task<PedidoDto> Handle(AtribuirPedidoCommand command, CancellationToken cancellationToken)
    {
        var entregador = await _usuarioRepository.ObterAsync(command.EntregadorId);
        if (entregador == null)
            throw new InvalidOperationException("Colaborador não encontrado");

        var pedido = await _pedidoRepository.ObterPorIdAsync(command.PedidoId);
        if (pedido == null)
            throw new InvalidOperationException("Pedido não encontrado");

        var sucesso = pedido.AtribuirAoEntregador(command.EntregadorId, command.Versao);
        if (!sucesso)
            throw new InvalidOperationException("Pedido não pode ser atribuído. Pode já estar atribuído a outro colaborador ou a versão está desatualizada.");

        var atualizado = await _pedidoRepository.AtribuirAsync(pedido);
        if (!atualizado)
            throw new InvalidOperationException("Falha ao atribuir pedido devido a conflito de concorrência");

        await CriarLogAtribuicao(pedido, command, entregador);

        await Notificar(pedido, command, entregador);

        return pedido.MapearParaDto();
    }

    private async Task Notificar(Domain.Entities.Pedido pedido, AtribuirPedidoCommand command, Domain.Entities.Usuario entregador)
    {
        await NotificarClienteEnvolvido(pedido);
        await NotificarEntregadorEnvolvido(pedido, command);
        await NotificarAdministradores(pedido, entregador);
        await NotificarColaboradores(pedido, command);
    }

    private async Task NotificarClienteEnvolvido(Domain.Entities.Pedido pedido)
    {
        var notificacaoCliente = new NotificacaoDto(
           ETipoNotificacaoPedido.PedidoAtribuido,
           ETipoNotificacaoPedido.PedidoAtribuido.ObterDescricao(),
           $"Seu pedido #{pedido.NumeroPedido} foi atribuído a um entregador",
           new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido, Status = pedido.Status.ObterDescricao() },
           DateTime.UtcNow
       );

        await _notificacaoService.NotificarUsuarioAsync(pedido.ClienteId, notificacaoCliente);
    }

    private async Task NotificarEntregadorEnvolvido(Domain.Entities.Pedido pedido, AtribuirPedidoCommand command)
    {
        var notificacaoEntregador = new NotificacaoDto(
            ETipoNotificacaoPedido.PedidoAtribuidoComSucesso,
            ETipoNotificacaoPedido.PedidoAtribuidoComSucesso.ObterDescricao(),
            $"Pedido #{pedido.NumeroPedido} atribuído com sucesso a você",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido },
            DateTime.UtcNow
        );

        await _notificacaoService.NotificarUsuarioAsync(command.EntregadorId, notificacaoEntregador);
    }

    private async Task NotificarAdministradores(Domain.Entities.Pedido pedido, Domain.Entities.Usuario entregador)
    {
        var notificacaoAdmin = new NotificacaoDto(
            ETipoNotificacaoPedido.PedidoAtribuido,
            ETipoNotificacaoPedido.PedidoAtribuido.ObterDescricao(),
            $"Pedido #{pedido.NumeroPedido} atribuído a {entregador.Nome}",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido, Entregador = entregador.Nome },
            DateTime.UtcNow
        );
        await _notificacaoService.NotificarRoleAsync("Administrador", notificacaoAdmin);
    }

    private async Task NotificarColaboradores(Domain.Entities.Pedido pedido, AtribuirPedidoCommand command)
    {
        var notificacaoColaboradores = new NotificacaoDto(
            ETipoNotificacaoPedido.PedidoReivindicado,
            ETipoNotificacaoPedido.PedidoReivindicado.ObterDescricao(),
            $"Pedido #{pedido.NumeroPedido} foi atribuído a outro colaborador",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido },
            DateTime.UtcNow
        );
        await _notificacaoService.NotificarRoleExcetoUsuarioAsync("Colaborador", command.EntregadorId, notificacaoColaboradores);
    }

    private async Task CriarLogAtribuicao(Domain.Entities.Pedido pedido, AtribuirPedidoCommand command, Domain.Entities.Usuario entregador)
    {
        await _mediator.Send(
            new CriarLogCommand(command.EntregadorId,EStatusPedido.AtribuidoAoEntregador.ObterDescricao(),
           "Pedido",pedido.Id, $"Pedido {pedido.NumeroPedido} atribuído ao colaborador {entregador.Nome}")
            );
    }
}

namespace TechsysLog.Control.Application.Handlers.Pedido.Command;

public class CriarPedidoCommandHandler(
    IMediator mediator,
    IPedidoRepository pedidoRepository,
    IUsuarioRepository usuarioRepository,
    INotificacaoService notificacaoService) : IRequestHandler<CriarPedidoCommand, PedidoDto>
{
    private readonly IMediator _mediator = mediator;
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly INotificacaoService _notificacaoService = notificacaoService;

    public async Task<PedidoDto> Handle(CriarPedidoCommand command, CancellationToken cancellationToken)
    {
        var cliente = await _usuarioRepository.ObterAsync(command.ClienteId);
        if (cliente == null)
            throw new InvalidOperationException("Cliente não encontrado");

        var pedido = MapperPedido(command, MapperEndereco(command.PedidoDto.EnderecoEntrega));

        await _pedidoRepository.AddAsync(pedido);

        await CriarLog(pedido, command);

        await Notificar(pedido);
        
        return pedido.MapearParaDto();
    }

    private static Domain.Entities.Endereco MapperEndereco(EnderecoDto enderecoDto)
    {
        return new Domain.Entities.Endereco(
            enderecoDto.CEP,
            enderecoDto.Rua,
            enderecoDto.Numero,
            enderecoDto.Bairro,
            enderecoDto.Cidade,
            enderecoDto.Estado,
            enderecoDto.Complemento
        );
    }

    private static Domain.Entities.Pedido MapperPedido(CriarPedidoCommand command, Domain.Entities.Endereco endereco)
    {
        return new Domain.Entities.Pedido(
            command.PedidoDto.Descricao,
            command.PedidoDto.Valor,
            endereco,
            command.ClienteId
        );
    }

    private async Task CriarLog(Domain.Entities.Pedido pedido, CriarPedidoCommand command)
    {
        await _mediator.Send(new CriarLogCommand(
            command.ClienteId, "Criar", "Pedido", pedido.Id,
            $"Pedido {pedido.NumeroPedido} criado com valor R$ {pedido.Valor}")
        );
    }

    private async Task Notificar(Domain.Entities.Pedido pedido)
    {
        await NotificarColaboradores(pedido);
        await NotificarAdministradores(pedido);
    }

    private async Task NotificarColaboradores(Domain.Entities.Pedido pedido)
    {
        var notificacaoColaborador = new NotificacaoDto(
            ETipoNotificacaoPedido.NovoPedido,
            ETipoNotificacaoPedido.NovoPedido.ObterDescricao(),
            $"Pedido #{pedido.NumeroPedido} disponível para entrega - R$ {pedido.Valor:F2}",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido },
            DateTime.UtcNow
        );
        await _notificacaoService.NotificarRoleAsync("Colaborador", notificacaoColaborador);
    }

    private async Task NotificarAdministradores(Domain.Entities.Pedido pedido)
    {
        var notificacaoAdmin = new NotificacaoDto(
            ETipoNotificacaoPedido.NovoPedido,
            ETipoNotificacaoPedido.NovoPedido.ObterDescricao(),
            $"Pedido #{pedido.NumeroPedido} criado - R$ {pedido.Valor:F2}",
            new { PedidoId = pedido.Id, NumeroPedido = pedido.NumeroPedido },
            DateTime.UtcNow
        );
        await _notificacaoService.NotificarRoleAsync("Administrador", notificacaoAdmin);
    }
}

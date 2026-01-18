namespace TechsysLog.Control.Application.Handlers.Pedido.Query;

public class ObterPainelPedidosQueryHandler(IPedidoRepository pedidoRepository) : IRequestHandler<ObterPainelPedidosQuery, PainelPedidosDto>
{
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;

    public async Task<PainelPedidosDto> Handle(ObterPainelPedidosQuery request, CancellationToken cancellationToken)
    {
        var resultado = await _pedidoRepository.ObterQuantidadeStatusAsync();
        return MapearParaDto(resultado);
    }

    private static PainelPedidosDto MapearParaDto(IDictionary<EStatusPedido, long> quantidadeStatus)
    {
        quantidadeStatus.TryGetValue(EStatusPedido.AguardandoAtribuicao, out var pendentes);
        quantidadeStatus.TryGetValue(EStatusPedido.AtribuidoAoEntregador, out var atribuidos);
        quantidadeStatus.TryGetValue(EStatusPedido.EmTransito, out var emTransito);
        quantidadeStatus.TryGetValue(EStatusPedido.Entregue, out var entregues);

        var total = pendentes + atribuidos + emTransito + entregues;
        return new PainelPedidosDto(pendentes, atribuidos, emTransito, entregues, total);
    }
}
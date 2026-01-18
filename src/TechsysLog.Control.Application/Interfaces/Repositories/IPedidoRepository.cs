namespace TechsysLog.Control.Application.Interfaces.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> ObterPorIdAsync(string id);
    Task<IEnumerable<Pedido>> ObterPedidosPendentesAsync();
    Task<Pedido> AddAsync(Pedido pedido);
    Task<bool> AtualizarStatusAsync(Pedido pedido);
    Task<bool> AtribuirAsync(Pedido pedido);
    Task<(IEnumerable<Pedido> Itens, int Total)> ObterAsync(ObterTodosPedidosQuery filtro);
    Task<(IEnumerable<Pedido> Itens, int Total)> ObterAsync(ObterMeusPedidosQuery filtroQuery);
    Task<(IEnumerable<Pedido> Itens, int Total)> ObterAtribuidosAsync(ObterPedidosAtribuidosQuery filtroQuery);
    Task<IDictionary<EStatusPedido, long>> ObterQuantidadeStatusAsync();
}

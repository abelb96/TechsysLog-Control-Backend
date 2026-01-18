using TechsysLog.Control.Application.Interfaces.Repositories;

namespace TechsysLog.Control.Infrastructure.Repositories;

public class PedidoRepository(MongoDbContext context) : IPedidoRepository
{
    private readonly MongoDbContext _context = context;

    public async Task<Pedido?> ObterPorIdAsync(string id)
    {
        return await _context.Pedidos.Find(o => o.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Pedido>> ObterPedidosPendentesAsync()
    {
        return await _context.Pedidos
            .Find(o => o.Status == EStatusPedido.AguardandoAtribuicao)
            .SortByDescending(e => e.CriadoEm)
            .ToListAsync();
    }

    public async Task<Pedido> AddAsync(Pedido pedido)
    {
        await _context.Pedidos.InsertOneAsync(pedido);
        return pedido;
    }

    public async Task<bool> AtualizarStatusAsync(Pedido pedido)
    {
        var filtro = Builders<Pedido>.Filter.And(
            Builders<Pedido>.Filter.Eq(o => o.Id, pedido.Id),
            Builders<Pedido>.Filter.Eq(o => o.Versao, pedido.Versao - 1)
        );

        var atualizacao = Builders<Pedido>.Update
        .Set(x => x.Status, pedido.Status)
        .Set(x => x.AtualizadoEm, pedido.AtualizadoEm)
        .Inc(x => x.Versao, pedido.Versao);

        if (pedido.EntregueEm != null)
            atualizacao = atualizacao.Set(x => x.EntregueEm, pedido.EntregueEm);

        var result = await _context.Pedidos.UpdateOneAsync(filtro, atualizacao);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> AtribuirAsync(Pedido pedido)
    {
        var filtro = Builders<Pedido>.Filter.And(
            Builders<Pedido>.Filter.Eq(o => o.Id, pedido.Id),
            Builders<Pedido>.Filter.Eq(o => o.Versao, pedido.Versao - 1)
        );

        var atualizacao = Builders<Pedido>.Update
        .Set(x => x.EntregadorId, pedido.EntregadorId)
        .Set(x => x.Status, pedido.Status)
        .Set(x => x.AtribuidoEm, pedido.AtribuidoEm)
        .Set(x => x.AtualizadoEm, pedido.AtualizadoEm)
        .Inc(x => x.Versao, pedido.Versao);

        var result = await _context.Pedidos.UpdateOneAsync(filtro, atualizacao);
        return result.ModifiedCount > 0;
    }

    public async Task<(IEnumerable<Pedido> Itens, int Total)> ObterAsync(ObterTodosPedidosQuery filtroQuery)
    {
        var builder = Builders<Pedido>.Filter;
        var filtro = builder.Empty;

        if (!string.IsNullOrWhiteSpace(filtroQuery.NumeroPedido))
            filtro &= builder.Regex(p => p.NumeroPedido, new MongoDB.Bson.BsonRegularExpression(filtroQuery.NumeroPedido, "i"));

        if (filtroQuery.Status.HasValue)
            filtro &= builder.Eq(p => p.Status, filtroQuery.Status.Value);

        if (filtroQuery.DataInicio.HasValue)
            filtro &= builder.Gte(p => p.CriadoEm, filtroQuery.DataInicio.Value);

        if (filtroQuery.DataFim.HasValue)
            filtro &= builder.Lte(p => p.CriadoEm, filtroQuery.DataFim.Value.AddDays(1));

        if (filtroQuery.ValorMinimo.HasValue)
            filtro &= builder.Gte(p => p.Valor, filtroQuery.ValorMinimo.Value);

        if (filtroQuery.ValorMaximo.HasValue)
            filtro &= builder.Lte(p => p.Valor, filtroQuery.ValorMaximo.Value);

        if (!string.IsNullOrWhiteSpace(filtroQuery.Cidade))
            filtro &= builder.Regex(p => p.EnderecoEntrega.Cidade, new MongoDB.Bson.BsonRegularExpression(filtroQuery.Cidade, "i"));

        var total = (int)await _context.Pedidos.CountDocumentsAsync(filtro);
        var itens = await _context.Pedidos
            .Find(filtro)
            .SortByDescending(p => p.CriadoEm)
            .Skip((filtroQuery.Pagina - 1) * filtroQuery.TamanhoPagina)
            .Limit(filtroQuery.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }

    public async Task<(IEnumerable<Pedido> Itens, int Total)> ObterAsync(ObterMeusPedidosQuery filtroQuery)
    {
        var builder = Builders<Pedido>.Filter;
        var filtro = builder.Eq(p => p.ClienteId, filtroQuery.ClienteId);

        if (!string.IsNullOrWhiteSpace(filtroQuery.NumeroPedido))
            filtro &= builder.Regex(p => p.NumeroPedido, new MongoDB.Bson.BsonRegularExpression(filtroQuery.NumeroPedido, "i"));

        if (filtroQuery.Status.HasValue)
            filtro &= builder.Eq(p => p.Status, filtroQuery.Status.Value);

        if (filtroQuery.DataInicio.HasValue)
            filtro &= builder.Gte(p => p.CriadoEm, filtroQuery.DataInicio.Value);

        if (filtroQuery.DataFim.HasValue)
            filtro &= builder.Lte(p => p.CriadoEm, filtroQuery.DataFim.Value.AddDays(1));

        var total = (int)await _context.Pedidos.CountDocumentsAsync(filtro);
        var itens = await _context.Pedidos
            .Find(filtro)
            .SortByDescending(p => p.CriadoEm)
            .Skip((filtroQuery.Pagina - 1) * filtroQuery.TamanhoPagina)
            .Limit(filtroQuery.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }

    public async Task<(IEnumerable<Pedido> Itens, int Total)> ObterAtribuidosAsync(ObterPedidosAtribuidosQuery filtroQuery)
    {
        var builder = Builders<Pedido>.Filter;
        var filtro = builder.Eq(p => p.EntregadorId, filtroQuery.EntregadorId) &
                     builder.Ne(p => p.Status, EStatusPedido.Entregue);

        if (!string.IsNullOrWhiteSpace(filtroQuery.NumeroPedido))
            filtro &= builder.Regex(p => p.NumeroPedido, new MongoDB.Bson.BsonRegularExpression(filtroQuery.NumeroPedido, "i"));

        if (filtroQuery.Status.HasValue && filtroQuery.Status.Value != EStatusPedido.Entregue)
            filtro &= builder.Eq(p => p.Status, filtroQuery.Status.Value);

        if (filtroQuery.DataInicio.HasValue)
            filtro &= builder.Gte(p => p.AtribuidoEm, filtroQuery.DataInicio.Value);

        if (filtroQuery.DataFim.HasValue)
            filtro &= builder.Lte(p => p.AtribuidoEm, filtroQuery.DataFim.Value.AddDays(1));

        var total = (int)await _context.Pedidos.CountDocumentsAsync(filtro);

        var itens = await _context.Pedidos
            .Find(filtro)
            .ToListAsync();

        var itensOrdenados = itens
            .OrderBy(p => p.Status == EStatusPedido.AtribuidoAoEntregador ? 1 : 2)
            .ThenBy(p => p.AtribuidoEm ?? p.CriadoEm)
            .Skip((filtroQuery.Pagina - 1) * filtroQuery.TamanhoPagina)
            .Take(filtroQuery.TamanhoPagina);

        return (itensOrdenados, total);
    }

    public async Task <IDictionary<EStatusPedido, long>> ObterQuantidadeStatusAsync() 
    {
        var result = await _context.Pedidos.Aggregate()
        .Group(p => p.Status, g => new
        {
            Status = g.Key,
            Quantidade = g.LongCount()
        })
        .ToListAsync();
        return result.ToDictionary(x => x.Status, x => x.Quantidade);
    }
}

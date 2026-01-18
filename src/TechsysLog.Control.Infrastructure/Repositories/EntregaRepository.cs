using TechsysLog.Control.Application.Interfaces.Repositories;
using TechsysLog.Control.Application.Queries.Entrega;

namespace TechsysLog.Control.Infrastructure.Repositories;

public class EntregaRepository(MongoDbContext context) : IEntregaRepository
{
    private readonly MongoDbContext _context = context;

    public async Task<Entrega> AddAsync(Entrega entrega)
    {
        await _context.Entregas.InsertOneAsync(entrega);
        return entrega;
    }

    public async Task<(IEnumerable<Entrega> Itens, int Total)> ObterMinhas(ObterMinhasEntregasQuery filtroQuery)
    {
        var builder = Builders<Entrega>.Filter;
        var filtro = builder.Eq(p => p.EntregadorId, filtroQuery.EntregadorId);

        if (!string.IsNullOrWhiteSpace(filtroQuery.NumeroPedido))
            filtro &= builder.Regex(p => p.NumeroPedido, new MongoDB.Bson.BsonRegularExpression(filtroQuery.NumeroPedido, "i"));

        if (filtroQuery.DataInicio.HasValue)
            filtro &= builder.Gte(p => p.DataHora, filtroQuery.DataInicio.Value);

        if (filtroQuery.DataFim.HasValue)
            filtro &= builder.Lte(p => p.DataHora, filtroQuery.DataFim.Value.AddDays(1));

        var total = (int)await _context.Entregas.CountDocumentsAsync(filtro);
        var itens = await _context.Entregas
            .Find(filtro)
            .SortByDescending(p => p.DataHora)
            .Skip((filtroQuery.Pagina - 1) * filtroQuery.TamanhoPagina)
            .Limit(filtroQuery.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }

    public async Task<(IEnumerable<Entrega> Itens, int Total)> ObterTodasAsync(ObterEntregasQuery filtroQuery)
    {
        var builder = Builders<Entrega>.Filter;
        var filter = builder.Empty;

        if (!string.IsNullOrWhiteSpace(filtroQuery.NumeroPedido))
            filter &= builder.Regex(e => e.NumeroPedido, new MongoDB.Bson.BsonRegularExpression(filtroQuery.NumeroPedido, "i"));

        if (filtroQuery.DataInicio.HasValue)
            filter &= builder.Gte(e => e.DataHora, filtroQuery.DataInicio.Value);

        if (filtroQuery.DataFim.HasValue)
            filter &= builder.Lte(e => e.DataHora, filtroQuery.DataFim.Value.AddDays(1));

        var total = (int)await _context.Entregas.CountDocumentsAsync(filter);

        var itens = await _context.Entregas
            .Find(filter)
            .SortByDescending(e => e.DataHora)
            .Skip((filtroQuery.Pagina - 1) * filtroQuery.TamanhoPagina)
            .Limit(filtroQuery.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }
}

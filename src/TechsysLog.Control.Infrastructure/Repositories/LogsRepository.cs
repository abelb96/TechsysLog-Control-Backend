using TechsysLog.Control.Application.Interfaces.Repositories;
using TechsysLog.Control.Application.Queries.Log;

namespace TechsysLog.Control.Infrastructure.Repositories;

public class LogRepository(MongoDbContext context) : ILogRepository
{
    private readonly MongoDbContext _context = context;

    public async Task<Log> AddAsync(Log log)
    {
        await _context.Logs.InsertOneAsync(log);
        return log;
    }

    public async Task<(IEnumerable<Log> Itens, int Total)> ObterLogsAsync(ObterLogsQuery filtroQuery)
    {
        var builder = Builders<Log>.Filter;
        var filtro = builder.Empty;

        if (!string.IsNullOrWhiteSpace(filtroQuery.Acao))
            filtro &= builder.Regex(l => l.Acao, new MongoDB.Bson.BsonRegularExpression(filtroQuery.Acao, "i"));

        if (!string.IsNullOrWhiteSpace(filtroQuery.Entidade))
            filtro &= builder.Regex(l => l.Entidade, new MongoDB.Bson.BsonRegularExpression(filtroQuery.Entidade, "i"));

        if (filtroQuery.UsuarioId.HasValue)
            filtro &= builder.Eq(l => l.UsuarioId, filtroQuery.UsuarioId.Value);

        if (filtroQuery.DataInicio.HasValue)
            filtro &= builder.Gte(l => l.DataHora, filtroQuery.DataInicio.Value);

        if (filtroQuery.DataFim.HasValue)
            filtro &= builder.Lte(l => l.DataHora, filtroQuery.DataFim.Value.AddDays(1));

        if (!string.IsNullOrWhiteSpace(filtroQuery.NumeroPedido))
            filtro &= builder.Regex(l => l.Detalhes, new MongoDB.Bson.BsonRegularExpression(filtroQuery.NumeroPedido, "i"));

        var total = (int)await _context.Logs.CountDocumentsAsync(filtro);
        var itens = await _context.Logs
            .Find(filtro)
            .SortByDescending(l => l.DataHora)
            .Skip((filtroQuery.Pagina - 1) * filtroQuery.TamanhoPagina)
            .Limit(filtroQuery.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }
}

using TechsysLog.Control.Application.Interfaces.Repositories;

namespace TechsysLog.Control.Infrastructure.Repositories;

public class IdempotenciaRepository(MongoDbContext context) : IIdempotenciaRepository
{
    private readonly MongoDbContext _context = context;

    public async Task<IdempotenciaRequest?> ObterPorChaveAsync(string chaveIdempotencia)
    {
        return await _context.IdempotenciaRequests
            .Find(i => i.ChaveIdempotencia == chaveIdempotencia)
            .FirstOrDefaultAsync();
    }

    public async Task<IdempotenciaRequest> CriarAsync(IdempotenciaRequest request)
    {
        await _context.IdempotenciaRequests.InsertOneAsync(request);
        return request;
    }
}

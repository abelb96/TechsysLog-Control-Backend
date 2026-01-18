namespace TechsysLog.Control.Application.Interfaces.Repositories;

public interface IIdempotenciaRepository
{
    Task<IdempotenciaRequest?> ObterPorChaveAsync(string chaveIdempotencia);
    Task<IdempotenciaRequest> CriarAsync(IdempotenciaRequest request);
}

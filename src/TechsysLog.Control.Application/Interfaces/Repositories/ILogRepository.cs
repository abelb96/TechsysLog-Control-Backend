using TechsysLog.Control.Application.Queries.Log;

namespace TechsysLog.Control.Application.Interfaces.Repositories;

public interface ILogRepository
{
    Task<Log> AddAsync(Log log);
    Task<(IEnumerable<Log> Itens, int Total)> ObterLogsAsync(ObterLogsQuery filtroQuery);
}

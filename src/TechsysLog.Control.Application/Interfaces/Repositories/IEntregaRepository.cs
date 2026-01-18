namespace TechsysLog.Control.Application.Interfaces.Repositories;

public interface IEntregaRepository
{
    Task<Entrega> AddAsync(Entrega entrega);
    Task<(IEnumerable<Entrega> Itens, int Total)> ObterMinhas(ObterMinhasEntregasQuery filtroQuery);
    Task<(IEnumerable<Entrega> Itens, int Total)> ObterTodasAsync(ObterEntregasQuery filtroQuery);
}

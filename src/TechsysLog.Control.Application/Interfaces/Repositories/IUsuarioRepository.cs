namespace TechsysLog.Control.Application.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterAsync(Guid id);
    Task<Usuario?> ObterAsync(string email);
    Task<Usuario> AddAsync(Usuario usuario);
    Task<bool> EmailExisteAsync(string email);
}

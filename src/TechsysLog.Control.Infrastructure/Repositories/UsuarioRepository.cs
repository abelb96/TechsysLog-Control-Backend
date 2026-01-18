using TechsysLog.Control.Application.Interfaces.Repositories;

namespace TechsysLog.Control.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly SqlServerDbContext _context;

    public UsuarioRepository(SqlServerDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterAsync(Guid id) => 
        await _context.Usuarios.FindAsync(id);

    public async Task<Usuario?> ObterAsync(string email) 
        => await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<Usuario> AddAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<bool> EmailExisteAsync(string email) 
        => await _context.Usuarios.AnyAsync(u => u.Email == email);
}

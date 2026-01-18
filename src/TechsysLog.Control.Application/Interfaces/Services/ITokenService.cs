namespace TechsysLog.Control.Application.Interfaces.Services;

public interface ITokenService
{
    string GerarToken(Usuario usuario);
    Guid? ValidarToken(string token);
}

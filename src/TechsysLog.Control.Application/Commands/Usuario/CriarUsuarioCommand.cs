namespace TechsysLog.Control.Application.Commands.Usuario;

public record CriarUsuarioCommand(CriarUsuarioDto UsuarioDto) : IRequest<UsuarioDto>;

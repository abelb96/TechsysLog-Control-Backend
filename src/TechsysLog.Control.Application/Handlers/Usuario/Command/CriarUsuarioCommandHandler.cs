using TechsysLog.Control.Application.Commands.Usuario;

namespace TechsysLog.Control.Application.Handlers.Usuario.Command;

public class CriarUsuarioCommandHandler(IMediator mediator ,IUsuarioRepository usuarioRepository, 
    IPasswordHasher<Domain.Entities.Usuario> hasher) : IRequestHandler<CriarUsuarioCommand, UsuarioDto>
{
    private readonly IMediator _mediator = mediator;   
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IPasswordHasher<Domain.Entities.Usuario> _hasher = hasher;

    public async Task<UsuarioDto> Handle(CriarUsuarioCommand request, CancellationToken cancellationToken)
    {
        if (await _usuarioRepository.EmailExisteAsync(request.UsuarioDto.Email))
            throw new InvalidOperationException("Email já cadastrado");

        var usuario = new Domain.Entities.Usuario(request.UsuarioDto.Nome, request.UsuarioDto.Email, request.UsuarioDto.Senha, request.UsuarioDto.Role);

        usuario.AdicionarSenhaHash(_hasher.HashPassword(usuario, request.UsuarioDto.Senha));

        await _usuarioRepository.AddAsync(usuario);

        await CriarLog(usuario);

        return new UsuarioDto(usuario.Id, usuario.Nome, usuario.Email, usuario.Role, usuario.CriadoEm, usuario.Ativo);
    }

    private async Task CriarLog(Domain.Entities.Usuario usuario) 
    {
        await _mediator.Send(new CriarLogCommand(
            usuario.Id, "Criar", "Usuario", usuario.Id.ToString(),
            $"Usuário {usuario.Nome} criado com perfil {usuario.Role}")
        );
    }
}

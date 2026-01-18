using TechsysLog.Control.Application.Commands.Login;

namespace TechsysLog.Control.Application.Handlers.Auth.Command;

public class LoginCommandHandler(IMediator mediator, IUsuarioRepository usuarioRepository, ITokenService tokenService, 
    IPasswordHasher<Domain.Entities.Usuario> hasher) : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IMediator _mediator = mediator;
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly ITokenService _tokenService = tokenService;
    private readonly IPasswordHasher<Domain.Entities.Usuario> _hasher = hasher;

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.ObterAsync(request.LoginDto.Email);

        if (usuario is null || _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, request.LoginDto.Senha) == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Email ou senha inválidos");

        if (!usuario.Ativo)
            throw new UnauthorizedAccessException("Usuário inativo");

        var token = _tokenService.GerarToken(usuario);

        await CriarLog(usuario);

        var usuarioDto = new UsuarioDto(usuario.Id, usuario.Nome, usuario.Email, usuario.Role, usuario.CriadoEm, usuario.Ativo);
        return new AuthResponseDto(token, usuarioDto);
    }

    private async Task CriarLog(Domain.Entities.Usuario usuario)
    {
        await _mediator.Send(
            new CriarLogCommand(
            usuario.Id, "LOGIN", "Usuario", usuario.Id.ToString(), "Login realizado com sucesso")
        );
    }
}

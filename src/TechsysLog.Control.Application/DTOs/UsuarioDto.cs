namespace TechsysLog.Control.Application.DTOs;

public record UsuarioDto(
    Guid Id,
    string Nome,
    string Email,
    ERoleUsuario Role,
    DateTime CriadoEm,
    bool Ativo
);

public record CriarUsuarioDto(
    string Nome,
    string Email,
    string Senha,
    ERoleUsuario Role
);

public record LoginDto(
    string Email,
    string Senha
);

public record AuthResponseDto(
    string Token,
    UsuarioDto Usuario
);

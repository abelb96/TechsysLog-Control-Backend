namespace TechsysLog.Control.Application.DTOs;

public record EnderecoDto(
    string CEP,
    string Rua,
    string Numero,
    string Bairro,
    string Cidade,
    string Estado,
    string? Complemento = null
);

public record EnderecoResponseDto(
    string CEP,
    string Rua,
    string Bairro,
    string Cidade,
    string Estado
);

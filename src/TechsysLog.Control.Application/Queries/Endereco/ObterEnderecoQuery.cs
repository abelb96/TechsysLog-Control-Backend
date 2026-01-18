namespace TechsysLog.Control.Application.Queries.Endereco;

public record ObterEnderecoQuery(string Cep) : IRequest<EnderecoResponseDto?>;

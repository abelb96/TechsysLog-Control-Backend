using TechsysLog.Control.Application.Queries.Endereco;

namespace TechsysLog.Control.Application.Handlers.Endereco.Query;

public class ObterEnderecoQueryHandler : IRequestHandler<ObterEnderecoQuery, EnderecoResponseDto?>
{
    private readonly IEnderecoService _enderecoService;

    public ObterEnderecoQueryHandler(IEnderecoService enderecoService)
    {
        _enderecoService = enderecoService;
    }

    public async Task<EnderecoResponseDto?> Handle(ObterEnderecoQuery request, CancellationToken cancellationToken)
    {
        var endereco = await _enderecoService.ObterEnderecoAsync(request.Cep);
        if (endereco == null)
            return null;

        return new EnderecoResponseDto(
            endereco.CEP,
            endereco.Rua,
            endereco.Bairro,
            endereco.Cidade,
            endereco.Estado
        );
    }
}

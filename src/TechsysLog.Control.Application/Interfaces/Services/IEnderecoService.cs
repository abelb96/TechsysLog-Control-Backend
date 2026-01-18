namespace TechsysLog.Control.Application.Interfaces.Services;

public interface IEnderecoService
{
    Task<Endereco?> ObterEnderecoAsync(string cep);
}

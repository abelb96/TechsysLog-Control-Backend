namespace TechsysLog.Control.Domain.Entities;

public class Endereco
{
    public string CEP { get; private set; }
    public string Rua { get; private set; }
    public string Numero { get; private set; }
    public string Bairro { get; private set; }
    public string Cidade { get; private set; }
    public string Estado { get; private set; }
    public string? Complemento { get; private set; }

    public Endereco(string cep, string rua, string numero, string bairro,
                   string cidade, string estado, string? complemento = null)
    {
        if (string.IsNullOrWhiteSpace(cep))
            throw new ArgumentException("CEP é obrigatório", nameof(cep));

        if (string.IsNullOrWhiteSpace(rua))
            throw new ArgumentException("Rua é obrigatória", nameof(rua));

        if (string.IsNullOrWhiteSpace(bairro))
            throw new ArgumentException("Bairro é obrigatório", nameof(bairro));

        if (string.IsNullOrWhiteSpace(cidade))
            throw new ArgumentException("Cidade é obrigatória", nameof(cidade));

        if (string.IsNullOrWhiteSpace(estado))
            throw new ArgumentException("Estado é obrigatório", nameof(estado));

        CEP = cep;
        Rua = rua;
        Numero = numero;
        Bairro = bairro;
        Cidade = cidade;
        Estado = estado;
        Complemento = complemento;
    }
}

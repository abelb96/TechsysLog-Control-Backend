namespace TechsysLog.Control.API.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class IdempotenciaAttribute : Attribute
{
    public int MinutosExpiracao { get; set; } = 30;

    public string MensagemErro { get; set; } = "Um pedido igual foi feito recentemente. Tente novamente mais tarde.";

    public IdempotenciaAttribute()
    {
    }

    public IdempotenciaAttribute(int minutosExpiracao)
    {
        MinutosExpiracao = minutosExpiracao;
    }

    public IdempotenciaAttribute(int minutosExpiracao, string mensagemErro)
    {
        MinutosExpiracao = minutosExpiracao;
        MensagemErro = mensagemErro;
    }
}
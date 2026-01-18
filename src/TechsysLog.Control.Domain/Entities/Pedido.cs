using TechsysLog.Control.Domain.Enums;

namespace TechsysLog.Control.Domain.Entities;

public class Pedido
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; private set; }

    public string NumeroPedido { get; private set; }
    public string Descricao { get; private set; }
    public decimal Valor { get; private set; }
    public Endereco EnderecoEntrega { get; private set; }
    public Guid ClienteId { get; private set; }
    public Guid? EntregadorId { get; private set; }
    public EStatusPedido Status { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtribuidoEm { get; private set; }
    public DateTime? EntregueEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }
    public int Versao { get; private set; }

    protected Pedido() { }

    public Pedido(string descricao, decimal valor, Endereco enderecoEntrega, Guid clienteId)
    {
        Id = ObjectId.GenerateNewId().ToString();
        NumeroPedido = GerarNumeroPedido();
        Descricao = descricao ?? throw new ArgumentNullException(nameof(descricao));
        Valor = valor > 0 ? valor : throw new ArgumentException("Valor deve ser maior que zero", nameof(valor));
        EnderecoEntrega = enderecoEntrega ?? throw new ArgumentNullException(nameof(enderecoEntrega));
        ClienteId = clienteId;
        Status = EStatusPedido.AguardandoAtribuicao;
        CriadoEm = DateTime.UtcNow;
        Versao = 0;
    }

    public bool AtribuirAoEntregador(Guid entregadorId, int versaoAtual)
    {
        if (Versao != versaoAtual)
            return false;

        if (Status != EStatusPedido.AguardandoAtribuicao)
            return false;

        if (EntregadorId.HasValue)
            return false;

        EntregadorId = entregadorId;
        Status = EStatusPedido.AtribuidoAoEntregador;
        AtribuidoEm = DateTime.UtcNow;
        AtualizadoEm = DateTime.UtcNow;
        Versao++;

        return true;
    }

    public void IniciarTransito()
    {
        if (Status != EStatusPedido.AtribuidoAoEntregador)
            throw new InvalidOperationException("Pedido deve estar atribuído para iniciar trânsito");

        Status = EStatusPedido.EmTransito;
        AtualizadoEm = DateTime.UtcNow;
        Versao++;
    }

    public void MarcarComoEntregue()
    {
        if (Status != EStatusPedido.EmTransito)
            throw new InvalidOperationException("Pedido deve estar em trânsito para ser marcado como entregue");

        Status = EStatusPedido.Entregue;
        EntregueEm = DateTime.UtcNow;
        AtualizadoEm = DateTime.UtcNow;
        Versao++;
    }

    private string GerarNumeroPedido() => 
        $"PED-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";
}

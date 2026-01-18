namespace TechsysLog.Control.Domain.Entities;

public class Entrega
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; private set; }

    public string NumeroPedido { get; private set; }
    public Guid EntregadorId { get; private set; }
    public DateTime DataHora { get; private set; }

    protected Entrega() { }

    public Entrega(string numeroPedido, Guid entregadorId, DateTime dataHora)
    {
        Id = ObjectId.GenerateNewId().ToString();
        NumeroPedido = numeroPedido ?? throw new ArgumentNullException(nameof(numeroPedido));
        EntregadorId = entregadorId;
        DataHora = dataHora;
    }
}

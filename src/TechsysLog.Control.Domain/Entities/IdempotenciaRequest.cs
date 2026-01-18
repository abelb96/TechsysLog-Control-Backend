namespace TechsysLog.Control.Domain.Entities;

public class IdempotenciaRequest
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; private set; }

    public string ChaveIdempotencia { get; private set; }
    public string Endpoint { get; private set; }
    public string MetodoHttp { get; private set; }
    public Guid? UsuarioId { get; private set; }
    public string? RequestBody { get; private set; }
    public string? ResponseBody { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime ExpiraEm { get; private set; }

    protected IdempotenciaRequest() { }

    public IdempotenciaRequest(
        string chaveIdempotencia,
        string endpoint,
        string metodoHttp,
        Guid? usuarioId,
        string? requestBody,
        int minutosExpiracao = 30)
    {
        Id = ObjectId.GenerateNewId().ToString();
        ChaveIdempotencia = chaveIdempotencia ?? throw new ArgumentNullException(nameof(chaveIdempotencia));
        Endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint));
        MetodoHttp = metodoHttp ?? throw new ArgumentNullException(nameof(metodoHttp));
        UsuarioId = usuarioId;
        RequestBody = requestBody;
        CriadoEm = DateTime.UtcNow;
        ExpiraEm = DateTime.UtcNow.AddMinutes(minutosExpiracao);
    }
}

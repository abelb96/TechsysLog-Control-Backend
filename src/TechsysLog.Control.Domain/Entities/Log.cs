namespace TechsysLog.Control.Domain.Entities;

public class Log
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; private set; }
    public Guid? UsuarioId { get; private set; }
    public string Acao { get; private set; }
    public string Entidade { get; private set; }
    public string EntidadeId { get; private set; }
    public string? Detalhes { get; private set; }
    public DateTime DataHora { get; private set; }
    public string? EnderecoIp { get; private set; }
    public string? AgenteUsuario { get; private set; }

    protected Log() { }

    public Log(Guid? usuarioId, string acao, string entidade, string entidadeId,
                    string? detalhes = null, string? enderecoIp = null, string? agenteUsuario = null)
    {
        Id = ObjectId.GenerateNewId().ToString();
        UsuarioId = usuarioId;
        Acao = acao ?? throw new ArgumentNullException(nameof(acao));
        Entidade = entidade ?? throw new ArgumentNullException(nameof(entidade));
        EntidadeId = entidadeId ?? throw new ArgumentNullException(nameof(entidadeId));
        Detalhes = detalhes;
        DataHora = DateTime.UtcNow;
        EnderecoIp = enderecoIp;
        AgenteUsuario = agenteUsuario;
    }
}

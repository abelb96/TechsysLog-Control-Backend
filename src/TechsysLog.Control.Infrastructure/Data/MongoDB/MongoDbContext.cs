namespace TechsysLog.Control.Infrastructure.Data.MongoDB;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly IMongoClient _client;

    public MongoDbContext(IMongoClient mongoClient, string databaseName)
    {
        _client = mongoClient;
        _database = _client.GetDatabase(databaseName);
    }

    public IMongoCollection<Pedido> Pedidos => _database.GetCollection<Pedido>("pedidos");
    public IMongoCollection<Entrega> Entregas => _database.GetCollection<Entrega>("entregas");
    public IMongoCollection<Log> Logs => _database.GetCollection<Log>("logs");
    public IMongoCollection<IdempotenciaRequest> IdempotenciaRequests => _database.GetCollection<IdempotenciaRequest>("idempotencia_requests");

    public async Task ConfigurarAsync() 
        => await CriarIndicesAsync();

    private async Task CriarIndicesAsync()
    {
        await CriarIndicesPedidosAsync();
        await CriarIndicesEntregasAsync();
        await CriarIndicesLogsAsync();
        await CriarIndicesIdempotenciaAsync();
        await CriarIndiceTTLIdempotenciaAsync();
        await CriarIndicesCompostosPedidosAsync();
    }

    private async Task CriarIndicesPedidosAsync()
    {
        var indices = new List<CreateIndexModel<Pedido>>
        {
            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys.Ascending(x => x.NumeroPedido),
                new CreateIndexOptions { Unique = true, Name = "ux_pedidos_numeroPedido" }
            ),

            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys.Ascending(x => x.ClienteId),
                new CreateIndexOptions { Name = "ix_pedidos_clienteId" }
            ),

            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys.Ascending(x => x.EntregadorId),
                new CreateIndexOptions { Name = "ix_pedidos_entregadorId" }
            ),

            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys.Ascending(x => x.Status),
                new CreateIndexOptions { Name = "ix_pedidos_status" }
            ),

            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys.Descending(x => x.CriadoEm),
                new CreateIndexOptions { Name = "ix_pedidos_criadoEm_desc" }
            )
        };

        await Pedidos.Indexes.CreateManyAsync(indices);
    }

    private async Task CriarIndicesEntregasAsync()
    {
        var indices = new List<CreateIndexModel<Entrega>>
        {
            new CreateIndexModel<Entrega>(
                Builders<Entrega>.IndexKeys.Ascending(x => x.NumeroPedido),
                new CreateIndexOptions { Name = "ix_entregas_pedidoId" }
            ),

            new CreateIndexModel<Entrega>(
                Builders<Entrega>.IndexKeys.Ascending(x => x.EntregadorId),
                new CreateIndexOptions { Name = "ix_entregas_entregadorId" }
            ),

            new CreateIndexModel<Entrega>(
                Builders<Entrega>.IndexKeys.Descending(x => x.DataHora),
                new CreateIndexOptions { Name = "ix_entregas_dataHora_desc" }
            )
        };

        await Entregas.Indexes.CreateManyAsync(indices);
    }

    private async Task CriarIndicesLogsAsync()
    {
        var indices = new List<CreateIndexModel<Log>>
        {
            new CreateIndexModel<Log>(
                Builders<Log>.IndexKeys.Ascending(x => x.UsuarioId),
                new CreateIndexOptions { Name = "ix_logs_usuarioId" }
            ),

            new CreateIndexModel<Log>(
                Builders<Log>.IndexKeys.Descending(x => x.DataHora),
                new CreateIndexOptions { Name = "ix_logs_dataHora_desc" }
            ),

            new CreateIndexModel<Log>(
                Builders<Log>.IndexKeys.Ascending(x => x.Acao),
                new CreateIndexOptions { Name = "ix_logs_acao" }
            ),

            new CreateIndexModel<Log>(
                Builders<Log>.IndexKeys.Ascending(x => x.Entidade),
                new CreateIndexOptions { Name = "ix_logs_entidade" }
            )
        };

        await Logs.Indexes.CreateManyAsync(indices);
    }

    private async Task CriarIndicesIdempotenciaAsync()
    {
        var indices = new List<CreateIndexModel<IdempotenciaRequest>>
        {
            new CreateIndexModel<IdempotenciaRequest>(
                Builders<IdempotenciaRequest>.IndexKeys.Ascending(x => x.UsuarioId)
                .Ascending(x => x.Endpoint).Ascending(x => x.ChaveIdempotencia),
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_idempotencia_usuarioid_endpoint_chave"
                }
            ),
            new CreateIndexModel<IdempotenciaRequest>(
                Builders<IdempotenciaRequest>.IndexKeys.Ascending(x => x.UsuarioId),
                new CreateIndexOptions { Name = "ix_idempotencia_usuarioId" }
            ),
            new CreateIndexModel<IdempotenciaRequest>(
                Builders<IdempotenciaRequest>.IndexKeys.Ascending(x => x.Endpoint),
                new CreateIndexOptions { Name = "ix_idempotencia_endpoint" }
            ),
            new CreateIndexModel<IdempotenciaRequest>(
                Builders<IdempotenciaRequest>.IndexKeys.Descending(x => x.CriadoEm),
                new CreateIndexOptions { Name = "ix_idempotencia_criadoEm_desc" }
            )
        };

        await IdempotenciaRequests.Indexes.CreateManyAsync(indices);
    }


    private async Task CriarIndiceTTLIdempotenciaAsync()
    {
        var ttlIndexKeys = Builders<IdempotenciaRequest>.IndexKeys.Ascending(i => i.ExpiraEm);
        var ttlIndexOptions = new CreateIndexOptions { ExpireAfter = TimeSpan.Zero, Name = "ttl_idempotencia_expiraEm" };
        await IdempotenciaRequests.Indexes.CreateOneAsync(new CreateIndexModel<IdempotenciaRequest>(ttlIndexKeys, ttlIndexOptions));
    }


    private async Task CriarIndicesCompostosPedidosAsync()
    {
        var indices = new List<CreateIndexModel<Pedido>>
        {
            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys
                    .Ascending(x => x.ClienteId)
                    .Ascending(x => x.Status),
                new CreateIndexOptions { Name = "ix_pedidos_clienteId_status" }
            ),

            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys
                    .Ascending(x => x.EntregadorId)
                    .Ascending(x => x.Status),
                new CreateIndexOptions { Name = "ix_pedidos_entregadorId_status" }
            ),

            new CreateIndexModel<Pedido>(
                Builders<Pedido>.IndexKeys
                    .Ascending(x => x.Status)
                    .Descending(x => x.CriadoEm),
                new CreateIndexOptions { Name = "ix_pedidos_status_criadoEm_desc" }
            )
        };

        await Pedidos.Indexes.CreateManyAsync(indices);
    }
}

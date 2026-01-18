using TechsysLog.Control.API.Attributes;

namespace TechsysLog.Control.API.Middleware;

public class IdempotenciaMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly HashSet<string> MetodosHttpIdempotentes = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "PATCH", "DELETE"
    };

    public IdempotenciaMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IIdempotenciaRepository idempotenciaRepository)
    {
        if (!AplicarIdempotencia(context, out var atributoIdempotencia))
        {
            await _next(context);
            return;
        }

        var dadosRequisicao = await ObterDadosRequisicaoAsync(context);
        var chaveIdempotencia = GerarChaveIdempotencia(dadosRequisicao);

        await ProcessarRequisicaoIdempotenciaAsync(
            context,
            idempotenciaRepository,
            atributoIdempotencia!,
            dadosRequisicao,
            chaveIdempotencia);
    }

    private async Task ProcessarRequisicaoIdempotenciaAsync(
       HttpContext context,
       IIdempotenciaRepository repositorio,
       IdempotenciaAttribute atributo,
       DadosRequisicao dadosRequisicao,
       string chaveIdempotencia)
    {
        try
        {
            var requisicaoExistente = await repositorio.ObterPorChaveAsync(chaveIdempotencia);

            if (requisicaoExistente is not null)
            {
                await ResponderRequisicaoErroAsync(context);
                return;
            }

            await ExecutarNovaRequisicaoAsync(context, repositorio, atributo, dadosRequisicao, chaveIdempotencia);
        }
        catch (MongoException ex)
        {
            await ResponderRequisicaoErroAsync(context);
        }
    }

    private async Task ExecutarNovaRequisicaoAsync(
    HttpContext context,
    IIdempotenciaRepository repositorio,
    IdempotenciaAttribute atributo,
    DadosRequisicao dadosRequisicao,
    string chaveIdempotencia)
    {
        var novaRequisicao = CriarRegistroIdempotencia(chaveIdempotencia, dadosRequisicao, atributo.MinutosExpiracao);
        await repositorio.CriarAsync(novaRequisicao);

        await CapturarResponseOriginalAsync(context, chaveIdempotencia);
    }

    private async Task CapturarResponseOriginalAsync(
    HttpContext context,
    string chaveIdempotencia)
    {
        var streamOriginalResposta = context.Response.Body;

        using var streamCaptura = new MemoryStream();
        context.Response.Body = streamCaptura;

        try
        {
            await _next(context);

            var corpoResposta = await LerConteudoStreamAsync(streamCaptura);

            await CopiarRespostaStreamOriginalAsync(streamCaptura, streamOriginalResposta, context);
        }
        catch (Exception ex)
        {
            context.Response.Body = streamOriginalResposta;
            throw;
        }
        finally
        {
            context.Response.Body = streamOriginalResposta;
        }
    }

    private bool AplicarIdempotencia(HttpContext context, out IdempotenciaAttribute? atributo)
    {
        atributo = ObterAtributoIdempotencia(context);

        if (atributo is null)
            return false;

        var metodoHttp = context.Request.Method;
        return MetodoHttpIdempotente(metodoHttp);
    }

    private static IdempotenciaAttribute? ObterAtributoIdempotencia(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        return endpoint?.Metadata.GetMetadata<IdempotenciaAttribute>();
    }

    private static bool MetodoHttpIdempotente(string metodoHttp)
        => MetodosHttpIdempotentes.Contains(metodoHttp);

    private async Task<DadosRequisicao> ObterDadosRequisicaoAsync(HttpContext context)
    {
        var metodoHttp = context.Request.Method.ToUpperInvariant();
        var endpoint = context.Request.Path.ToString();
        var usuarioId = ObterUsuarioIdToken(context);
        var corpoRequisicao = await LerCorpoRequisicaoAsync(context.Request);

        return new DadosRequisicao(endpoint, metodoHttp, usuarioId, corpoRequisicao);
    }

    private static Guid? ObterUsuarioIdToken(HttpContext context)
    {
        var claimUsuarioId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(claimUsuarioId))
            return null;

        return Guid.TryParse(claimUsuarioId, out var usuarioGuid)
            ? usuarioGuid
            : null;
    }

    private static async Task<string?> LerCorpoRequisicaoAsync(HttpRequest request)
    {
        var requisicaoTemCorpo = request.ContentLength is null || request.ContentLength > 0;

        if (!requisicaoTemCorpo)
            return null;

        request.EnableBuffering();

        using var leitor = new StreamReader(
            request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 1024,
            leaveOpen: true);

        var corpo = await leitor.ReadToEndAsync();

        ResetarPosicaoStream(request.Body);

        return corpo;
    }

    private static void ResetarPosicaoStream(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;
    }

    private static async Task<string?> LerConteudoStreamAsync(MemoryStream stream)
    {
        if (stream.Length == 0)
            return null;

        stream.Position = 0;

        using var leitor = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        return await leitor.ReadToEndAsync();
    }

    private static async Task CopiarRespostaStreamOriginalAsync(
        MemoryStream streamCaptura,
        Stream streamOriginal,
        HttpContext context)
    {
        context.Response.Body = streamOriginal;
        streamCaptura.Position = 0;
        await streamCaptura.CopyToAsync(streamOriginal);
    }

    private async Task ResponderRequisicaoErroAsync(HttpContext context)
    {
        await ResponderJsonAsync(context, StatusCodes.Status429TooManyRequests, new
        {
            mensagem = "Requisição duplicada! Tente novamente mais tarde.",
        });
    }

    private static async Task ResponderJsonAsync(HttpContext context, int statusCode, object payload)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentLength = null;

        var json = JsonSerializer.Serialize(payload);
        await context.Response.WriteAsync(json);
        await context.Response.CompleteAsync();
    }

    private static IdempotenciaRequest CriarRegistroIdempotencia(
        string chave,
        DadosRequisicao dados,
        int minutosExpiracao)
    {
        return new IdempotenciaRequest(
            chave,
            dados.Endpoint,
            dados.MetodoHttp,
            dados.UsuarioId,
            dados.CorpoRequisicao,
            minutosExpiracao);
    }

    private static string GerarChaveIdempotencia(DadosRequisicao dados)
    {
        var conteudoParaHash = MontarConteudoParaHash(dados);
        var hashBytes = CalcularHash(conteudoParaHash);
        return ConverterParaBase64UrlSafe(hashBytes);
    }

    private static string MontarConteudoParaHash(DadosRequisicao dados)
        => $"{dados.Endpoint}|{dados.MetodoHttp}|{dados.UsuarioId}|{dados.CorpoRequisicao ?? ""}";

    private static byte[] CalcularHash(string conteudo)
    {
        var bytesConteudo = Encoding.UTF8.GetBytes(conteudo);
        return SHA256.HashData(bytesConteudo);
    }

    private static string ConverterParaBase64UrlSafe(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    private sealed record DadosRequisicao(
        string Endpoint,
        string MetodoHttp,
        Guid? UsuarioId,
        string? CorpoRequisicao);
}
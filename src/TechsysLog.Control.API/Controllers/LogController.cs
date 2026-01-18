using TechsysLog.Control.Application.Commands.Log;
using TechsysLog.Control.Application.Queries.Log;

namespace TechsysLog.Control.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LogController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = nameof(ERoleUsuario.Administrador))]
    public async Task<ActionResult<PaginacaoDto<LogDto>>> ObterLogs([FromQuery] FiltroLogDto filtro)
    {
        var consulta = new ObterLogsQuery(filtro.Pagina, filtro.TamanhoPagina,
            filtro.Acao, filtro.Entidade, filtro.UsuarioId,
            filtro.DataInicio, filtro.DataFim, filtro.NumeroPedido);

        var resultado = await _mediator.Send(consulta);

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<ActionResult> CriarLog([FromBody] CriarLogDto logDto)
    {
        var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException());

        var enderecoIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var command = new CriarLogCommand(usuarioId, logDto.Acao, logDto.Entidade, logDto.EntidadeId, enderecoIp);
        await _mediator.Send(command);

        return Ok();
    }
}

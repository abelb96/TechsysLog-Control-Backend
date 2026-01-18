using TechsysLog.Control.Application.Queries.Entrega;

namespace TechsysLog.Control.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{nameof(ERoleUsuario.Colaborador)}, {nameof(ERoleUsuario.Administrador)}")]
public class EntregaController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("minhas-entregas")]
    [Authorize(Roles = nameof(ERoleUsuario.Colaborador))]
    public async Task<ActionResult<IEnumerable<EntregaDto>>> ObterMinhas([FromQuery] FiltroEntregaDto filtro)
    {
        var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var consulta = new ObterMinhasEntregasQuery(usuarioId, filtro.Pagina, filtro.TamanhoPagina, 
            filtro.NumeroPedido, filtro.DataInicio, filtro.DataFim);
        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }

    [HttpGet]
    [Authorize(Roles = nameof(ERoleUsuario.Administrador))]
    public async Task<ActionResult<IEnumerable<EntregaDto>>> ObterTodas([FromQuery] FiltroEntregaDto filtro)
    {
        var consulta = new ObterEntregasQuery(filtro.Pagina, filtro.TamanhoPagina, filtro.NumeroPedido, 
            filtro.DataInicio, filtro.DataFim);
        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }
}

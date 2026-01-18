using TechsysLog.Control.API.Attributes;
using TechsysLog.Control.Application.Commands.Pedido;
using TechsysLog.Control.Application.Queries.Pedidos;

namespace TechsysLog.Control.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidoController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoDto>> Obter(string id)
    {
        var consulta = new ObterPedidosIdQuery(id);
        var resultado = await _mediator.Send(consulta);

        if (resultado == null)
            return NotFound();

        var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var papelUsuario = User.FindFirst(ClaimTypes.Role)?.Value;

        if ((papelUsuario != nameof(ERoleUsuario.Administrador)) && (resultado.ClienteId != usuarioId) && (resultado.EntregadorId != usuarioId))
            return Forbid();

        return Ok(resultado);
    }

    [HttpGet("pendentes")]
    [Authorize(Roles = $"{nameof(ERoleUsuario.Colaborador)}, {nameof(ERoleUsuario.Administrador)}")]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ObterPendentes()
    {
        var consulta = new ObterPedidosPendentesQuery();
        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }

    [HttpGet("meus-pedidos")]
    [Authorize(Roles = nameof(ERoleUsuario.Cliente))]
    public async Task<ActionResult<PaginacaoDto<PedidoDto>>> ObterMeus([FromQuery] FiltroPedidoDto filtro)
    {
        var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var consulta = new ObterMeusPedidosQuery(
            usuarioId, filtro.Pagina, filtro.TamanhoPagina,
            filtro.NumeroPedido, filtro.Status.HasValue ? (EStatusPedido)filtro.Status.Value : null,
            filtro.DataInicio, filtro.DataFim);

        var resultado = await _mediator.Send(consulta);

        return Ok(resultado);
    }

    [HttpGet("atribuidos")]
    [Authorize(Roles = nameof(ERoleUsuario.Colaborador))]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ObterAtribuidos([FromQuery] FiltroPedidoDto filtro)
    {
        var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var consulta = new ObterPedidosAtribuidosQuery(usuarioId, filtro.Pagina, filtro.TamanhoPagina,
            filtro.NumeroPedido, filtro.Status.HasValue ? (EStatusPedido)filtro.Status.Value : null,
            filtro.DataInicio, filtro.DataFim);

        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }

    [HttpGet]
    [Authorize(Roles = nameof(ERoleUsuario.Administrador))]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ObterTodos([FromQuery] FiltroPedidoDto filtro)
    {
        var comando = new ObterTodosPedidosQuery(
            filtro.Pagina, filtro.TamanhoPagina,
            filtro.NumeroPedido, filtro.Status.HasValue ? (EStatusPedido)filtro.Status.Value : null,
            filtro.DataInicio, filtro.DataFim,
            filtro.ValorMinimo, filtro.ValorMaximo, filtro.Cidade);

        var resultado = await _mediator.Send(comando);

        return Ok(resultado);
    }

    [HttpGet("painel-pedidos")]
    [Authorize(Roles = nameof(ERoleUsuario.Administrador))]
    public async Task<ActionResult<PainelPedidosDto>> ObterPainelPedidos()
    {
        var consulta = new ObterPainelPedidosQuery();
        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }

    [HttpPost]
    [Authorize(Roles = nameof(ERoleUsuario.Cliente))]
    [Idempotencia(30, "Um pedido igual foi feito recentemente. Tente novamente mais tarde.")]
    public async Task<ActionResult<PedidoDto>> Criar([FromBody] CriarPedidoDto pedidoDto)
    {
        try
        {
            var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
            var comando = new CriarPedidoCommand(pedidoDto, usuarioId);
            var resultado = await _mediator.Send(comando);
            return CreatedAtAction(nameof(Obter), new { id = resultado.Id }, resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("{id}/atribuir")]
    [Authorize(Roles = nameof(ERoleUsuario.Colaborador))]
    [Idempotencia(5)]
    public async Task<ActionResult<PedidoDto>> Atribuir(string id, [FromBody] int versao)
    {
        try
        {
            var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
            var comando = new AtribuirPedidoCommand(id, usuarioId, versao);
            var resultado = await _mediator.Send(comando);
            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = $"{nameof(ERoleUsuario.Colaborador)}, {nameof(ERoleUsuario.Administrador)}")]
    [Idempotencia(5)]
    public async Task<ActionResult<PedidoDto>> AtualizarStatus(string id, [FromBody] EStatusPedido status)
    {
        try
        {
            var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
            var comando = new AtualizarStatusPedidoCommand(id, status, usuarioId);
            var resultado = await _mediator.Send(comando);
            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}

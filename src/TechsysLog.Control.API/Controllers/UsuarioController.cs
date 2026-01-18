using TechsysLog.Control.Application.Commands.Usuario;

namespace TechsysLog.Control.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<UsuarioDto>> Criar([FromBody] CriarUsuarioDto usuarioDto)
    {
        try
        {
            var comando = new CriarUsuarioCommand(usuarioDto);
            var resultado = await _mediator.Send(comando);
            return StatusCode(StatusCodes.Status201Created, resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}

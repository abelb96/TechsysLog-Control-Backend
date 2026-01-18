using TechsysLog.Control.Application.Queries.Endereco;

namespace TechsysLog.Control.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnderecoController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("cep/{cep}")]
    public async Task<ActionResult<EnderecoResponseDto>> ObterEndereco(string cep)
    {
        var consulta = new ObterEnderecoQuery(cep);
        var resultado = await _mediator.Send(consulta);

        if (resultado == null)
            return NotFound(new { mensagem = "CEP não encontrado" });

        return Ok(resultado);
    }
}

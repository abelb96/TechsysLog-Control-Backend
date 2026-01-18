namespace TechsysLog.Control.Application.Commands.Entrega;

public record CriarEntregaCommand(CriarEntregaDto EntregaDto, Guid EntregadorId) : IRequest<EntregaDto>;

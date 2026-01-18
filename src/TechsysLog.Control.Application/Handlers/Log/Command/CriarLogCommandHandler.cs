namespace TechsysLog.Control.Application.Handlers.Log.Command;

public class CriarLogCommandHandler(ILogRepository logRepository) : IRequestHandler<CriarLogCommand>
{
    private readonly ILogRepository _logRepository = logRepository;

    public async Task Handle(CriarLogCommand logCommand, CancellationToken cancellationToken)
    {
        var log = new Domain.Entities.Log(logCommand.UsuarioId, logCommand.Acao, logCommand.Entidade, 
            logCommand.EntidadeId, logCommand.Detalhes, logCommand.EnderecoIp, logCommand.AgenteUsuario);

        await _logRepository.AddAsync(log);
    }
}

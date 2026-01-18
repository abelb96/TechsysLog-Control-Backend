using TechsysLog.Control.Domain.Entities;

namespace TechsysLog.Control.Application.Mapper;

public static class LogMapper
{
    public static LogDto MapearParaDto(this Log log)
    {
        return new LogDto(
            log.Id,
            log.UsuarioId,
            log.Acao,
            log.Entidade,
            log.EntidadeId,
            log.Detalhes,
            log.DataHora,
            log.EnderecoIp);
    }
}

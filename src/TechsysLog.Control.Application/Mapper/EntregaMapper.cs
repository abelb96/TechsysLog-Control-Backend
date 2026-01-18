using TechsysLog.Control.Domain.Entities;

namespace TechsysLog.Control.Application.Mapper;

public static class EntregaMapper
{
    public static EntregaDto MapearParaDto(this Entrega entrega)
    {
        return new EntregaDto(
            entrega.Id,
            entrega.NumeroPedido,
            entrega.DataHora
        );
    }
}

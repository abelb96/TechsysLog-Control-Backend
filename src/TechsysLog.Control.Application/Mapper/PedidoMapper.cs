using TechsysLog.Control.Domain.Entities;

namespace TechsysLog.Control.Application.Mapper;

public static class PedidoMapper
{
    public static PedidoDto MapearParaDto(this Pedido pedido)
    {
        var enderecoDto = new EnderecoDto(
            pedido.EnderecoEntrega.CEP,
            pedido.EnderecoEntrega.Rua,
            pedido.EnderecoEntrega.Numero,
            pedido.EnderecoEntrega.Bairro,
            pedido.EnderecoEntrega.Cidade,
            pedido.EnderecoEntrega.Estado,
            pedido.EnderecoEntrega.Complemento
        );

        return new PedidoDto(
            pedido.Id,
            pedido.NumeroPedido,
            pedido.Descricao,
            pedido.Valor,
            enderecoDto,
            pedido.ClienteId,
            pedido.EntregadorId,
            pedido.Status,
            pedido.CriadoEm,
            pedido.AtribuidoEm,
            pedido.EntregueEm,
            pedido.Versao
        );
    }
}

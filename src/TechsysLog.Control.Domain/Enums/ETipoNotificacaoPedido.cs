namespace TechsysLog.Control.Domain.Enums;

public enum ETipoNotificacaoPedido
{
    [Description("Novo Pedido")]
    NovoPedido = 1,
    [Description("Pedido Atribuído")]
    PedidoAtribuido = 2,
    [Description("Pedido Atribuído Com Sucesso")]
    PedidoAtribuidoComSucesso = 3,
    [Description("Pedido Reivindicado")]
    PedidoReivindicado = 4,
    [Description("O Status Do Pedido Foi Alterado")]
    StatusPedidoAlterado = 5,
}

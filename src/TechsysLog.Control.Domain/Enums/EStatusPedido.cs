namespace TechsysLog.Control.Domain.Enums;

public enum EStatusPedido
{
    [Description("Aguardando Atribuição")]
    AguardandoAtribuicao = 1,
    [Description("Atribuído A Um Entregador")]
    AtribuidoAoEntregador = 2,
    [Description("Em Trânsito")]
    EmTransito = 3,
    [Description("Entregue")]
    Entregue = 4
}
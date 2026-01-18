namespace TechsysLog.Control.Application.DTOs;

public record NotificacaoDto(
    ETipoNotificacaoPedido Tipo,
    string Titulo,
    string Mensagem,
    object? Dados,
    DateTime DataHora
);

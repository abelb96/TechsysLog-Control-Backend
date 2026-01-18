namespace TechsysLog.Control.Application.Commands.Login;

public record LoginCommand(LoginDto LoginDto) : IRequest<AuthResponseDto>;

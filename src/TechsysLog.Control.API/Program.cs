using TechsysLog.Control.API.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigurarServices();

var app = builder.Build();

app.ConfigurarAPP();
await app.ConfiguracaoInicialDB();

app.Run();
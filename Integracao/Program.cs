var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/hello", () => Results.Ok(new { mensagem = "Hello World da Integracao" }));

app.Run();

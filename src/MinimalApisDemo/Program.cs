using MinimalApisDemo.Produtos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ProdutoRepositorio>();

var app = builder.Build();

app.UseExceptionHandler();   // erros não tratados viram ProblemDetails

app.MapProdutos();           // cada módulo registra as próprias rotas

app.Run();

public partial class Program;   // permite testar com WebApplicationFactory

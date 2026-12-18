using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MinimalApisDemo.Produtos;
using Xunit;

namespace MinimalApisDemo.Tests;

public class ProdutosTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private sealed class ColetorDeLogs : ILoggerProvider, ILogger
    {
        public List<string> Mensagens { get; } = [];
        public ILogger CreateLogger(string categoryName) => categoryName == "Endpoints" ? this : Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Mensagens.Add(formatter(state, exception));
        public void Dispose() { }
    }

    [Fact]
    public async Task Post_valido_responde_201_com_Location()
    {
        var cliente = factory.CreateClient();

        var resposta = await cliente.PostAsJsonAsync("/produtos", new { nome = "Teclado", preco = 150 });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        Assert.StartsWith("/produtos/", resposta.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task Post_invalido_responde_400_com_os_erros_por_campo()
    {
        var cliente = factory.CreateClient();

        var resposta = await cliente.PostAsJsonAsync("/produtos", new { nome = "", preco = -1 });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.Contains("Nome", corpo);
        Assert.Contains("Preco", corpo);
    }

    [Fact]
    public async Task Get_de_produto_inexistente_responde_404()
    {
        var cliente = factory.CreateClient();

        var resposta = await cliente.GetAsync($"/produtos/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Produto_criado_pode_ser_consultado()
    {
        var cliente = factory.CreateClient();
        var criado = await (await cliente.PostAsJsonAsync("/produtos", new { nome = "Mouse", preco = 80 }))
            .Content.ReadFromJsonAsync<Produto>();

        var produto = await cliente.GetFromJsonAsync<Produto>($"/produtos/{criado!.Id}");

        Assert.Equal("Mouse", produto!.Nome);
    }

    [Fact]
    public async Task Filtro_do_grupo_registra_log_sem_alterar_o_handler()
    {
        var coletor = new ColetorDeLogs();
        var cliente = factory.WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<ILoggerProvider>(coletor)))
            .CreateClient();

        await cliente.GetAsync($"/produtos/{Guid.NewGuid()}");

        Assert.Contains(coletor.Mensagens, m => m.StartsWith("GET /produtos/"));
    }
}

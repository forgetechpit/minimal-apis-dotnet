using MinimalApisDemo.Filters;

namespace MinimalApisDemo.Produtos;

public static class ProdutosEndpoints
{
    public static RouteGroupBuilder MapProdutos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/produtos")
            .WithTags("Produtos")
            .AddEndpointFilter<LogFilter>();   // política do módulo

        grupo.MapGet("/{id:guid}", (Guid id, ProdutoRepositorio repositorio) =>
            repositorio.Obter(id) is { } produto
                ? Results.Ok(produto)
                : Results.NotFound());

        grupo.MapPost("/", (CriarProdutoRequest request, ProdutoRepositorio repositorio) =>
            {
                var produto = repositorio.Adicionar(request.Nome!, request.Preco);
                return Results.Created($"/produtos/{produto.Id}", produto);
            })
            .AddEndpointFilter<ValidacaoFilter<CriarProdutoRequest>>();

        return grupo;
    }
}

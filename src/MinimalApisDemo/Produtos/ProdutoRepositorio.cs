using System.Collections.Concurrent;

namespace MinimalApisDemo.Produtos;

public sealed class ProdutoRepositorio
{
    private readonly ConcurrentDictionary<Guid, Produto> _produtos = new();

    public Produto Adicionar(string nome, decimal preco)
    {
        var produto = new Produto(Guid.NewGuid(), nome, preco);
        _produtos[produto.Id] = produto;
        return produto;
    }

    public Produto? Obter(Guid id) => _produtos.GetValueOrDefault(id);
}

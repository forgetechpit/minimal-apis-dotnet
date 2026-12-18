using System.ComponentModel.DataAnnotations;

namespace MinimalApisDemo.Produtos;

public sealed record Produto(Guid Id, string Nome, decimal Preco);

public sealed record CriarProdutoRequest(
    [property: Required(ErrorMessage = "O nome é obrigatório.")]
    [property: StringLength(80, ErrorMessage = "O nome deve ter até 80 caracteres.")]
    string? Nome,

    [property: Range(0.01, 1_000_000, ErrorMessage = "O preço deve ficar entre 0,01 e 1.000.000.")]
    decimal Preco);

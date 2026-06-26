using Microsoft.EntityFrameworkCore;
using tcc.cadastro;
using tcc.Data;
using tcc.movimento;

namespace tcc.Services;

public sealed record ProdutoCatalogo(string Nome, string Categoria, decimal Preco, int EstoqueExibicao = 10);

public sealed record LinhaCompraFinalizada(
    string NomeProduto,
    int Quantidade,
    decimal ValorUnitario,
    decimal Subtotal);

public sealed record CompraFinalizadaResponse(
    Guid FornecedorId,
    string FornecedorCategoria,
    string FornecedorCnpj,
    string FornecedorEmail,
    IReadOnlyList<LinhaCompraFinalizada> Itens,
    decimal Total,
    DateTime DataCompraUtc);

public static class CatalogoFornecedorService
{
    public const string CategoriaComida = "Comida";
    public const string CategoriaBebida = "Bebida";

    private static readonly ProdutoCatalogo[] Catalogo =
    [
        new("Bolacha", CategoriaComida, 3.00m),
        new("Pão", CategoriaComida, 6.99m),
        new("Queijo", CategoriaComida, 12.99m),
        new("Batata", CategoriaComida, 5.99m),
        new("Suco", CategoriaBebida, 5.99m),
        new("Água", CategoriaBebida, 1.99m),
        new("Leite", CategoriaBebida, 8.99m)
    ];

    public static IReadOnlyList<string> CategoriasPermitidas => [CategoriaComida, CategoriaBebida];

    public static string NormalizarCategoria(string categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("A categoria é obrigatória.");

        var trimmed = categoria.Trim();
        if (trimmed.Equals(CategoriaComida, StringComparison.OrdinalIgnoreCase))
            return CategoriaComida;
        if (trimmed.Equals(CategoriaBebida, StringComparison.OrdinalIgnoreCase))
            return CategoriaBebida;

        throw new ArgumentException("Categoria inválida. Use Comida ou Bebida.");
    }

    public static bool IsCategoriaValida(string? categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria)) return false;
        return categoria.Trim().Equals(CategoriaComida, StringComparison.OrdinalIgnoreCase)
            || categoria.Trim().Equals(CategoriaBebida, StringComparison.OrdinalIgnoreCase);
    }

    public static IReadOnlyList<ProdutoCatalogo> GetProdutosPorCategoria(string categoria) =>
        Catalogo.Where(p => p.Categoria == NormalizarCategoria(categoria)).ToList();

    public static ProdutoCatalogo? ObterProduto(string nomeProduto, string categoriaFornecedor)
    {
        var cat = NormalizarCategoria(categoriaFornecedor);
        return Catalogo.FirstOrDefault(p =>
            p.Categoria == cat &&
            p.Nome.Equals(nomeProduto.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public static async Task EnsureCatalogoItensAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        var categoriasDb = await db.Categorias.ToListAsync(cancellationToken);
        var categoriaIds = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

        foreach (var nome in CategoriasPermitidas)
        {
            var existente = categoriasDb.FirstOrDefault(c =>
                c.Nome.Trim().Equals(nome, StringComparison.OrdinalIgnoreCase));
            if (existente is null)
            {
                var nova = new Categoria(nome);
                await db.Categorias.AddAsync(nova, cancellationToken);
                categoriasDb.Add(nova);
                categoriaIds[nome] = nova.Id;
            }
            else
            {
                if (!existente.IsAtivo)
                    existente.Reativar();
                categoriaIds[nome] = existente.Id;
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        foreach (var produto in Catalogo)
        {
            var categoryId = categoriaIds[produto.Categoria];
            var item = await db.Itens.FirstOrDefaultAsync(i =>
                i.IsAtivo && i.Nome == produto.Nome, cancellationToken);

            if (item is null)
            {
                await db.Itens.AddAsync(
                    new Item(produto.Nome, $"Catálogo {produto.Categoria}", categoryId, produto.Preco, 0),
                    cancellationToken);
            }
            else if (item.CategoryId is null)
            {
                item.Atualizar(item.Nome, item.Descricao, categoryId, item.ValorUnitario, item.QuantidadeEstoque);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public static async Task<CompraFinalizadaResponse> FinalizarCompraAsync(
        AppDbContext db,
        Guid fornecedorId,
        IReadOnlyList<(string NomeProduto, int Quantidade)> itens,
        CancellationToken cancellationToken = default)
    {
        if (itens.Count == 0)
            throw new ArgumentException("Adicione ao menos um item à compra.");

        var fornecedor = await db.Fornecedores.FirstOrDefaultAsync(f => f.IsAtivo && f.Id == fornecedorId, cancellationToken)
            ?? throw new ArgumentException("Fornecedor não encontrado.");

        var categoriaFornecedor = NormalizarCategoria(fornecedor.TipoCompra);
        var linhas = new List<LinhaCompraFinalizada>();
        var dataCompra = DateTime.UtcNow;

        foreach (var (nomeProduto, quantidade) in itens)
        {
            if (quantidade <= 0)
                throw new ArgumentException($"Quantidade inválida para {nomeProduto}.");

            var produtoCatalogo = ObterProduto(nomeProduto, categoriaFornecedor)
                ?? throw new ArgumentException($"Produto '{nomeProduto}' não disponível para fornecedores de {categoriaFornecedor}.");

            var item = await db.Itens.FirstOrDefaultAsync(i => i.IsAtivo && i.Nome == produtoCatalogo.Nome, cancellationToken)
                ?? throw new InvalidOperationException($"Item de catálogo '{produtoCatalogo.Nome}' não encontrado no banco.");

            var compra = new CompraFornecedor(fornecedorId, item.Id, quantidade, dataCompra);
            await db.ComprasFornecedor.AddAsync(compra, cancellationToken);
            item.ReporEstoque(quantidade);

            var subtotal = produtoCatalogo.Preco * quantidade;
            linhas.Add(new LinhaCompraFinalizada(produtoCatalogo.Nome, quantidade, produtoCatalogo.Preco, subtotal));
        }

        await db.SaveChangesAsync(cancellationToken);

        return new CompraFinalizadaResponse(
            fornecedor.Id,
            categoriaFornecedor,
            fornecedor.Cnpj,
            fornecedor.Email,
            linhas,
            linhas.Sum(l => l.Subtotal),
            dataCompra);
    }
}

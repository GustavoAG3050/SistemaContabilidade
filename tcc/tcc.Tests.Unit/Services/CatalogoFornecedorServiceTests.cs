using FluentAssertions;
using tcc.Services;

namespace tcc.Tests.Unit.Services;

public class CatalogoFornecedorServiceTests
{
    [Theory]
    [InlineData("Comida", 4)]
    [InlineData("bebida", 3)]
    public void GetProdutosPorCategoria_RetornaQuantidadeCorreta(string categoria, int esperado)
    {
        var produtos = CatalogoFornecedorService.GetProdutosPorCategoria(categoria);
        produtos.Should().HaveCount(esperado);
    }

    [Fact]
    public void ObterProduto_Bolacha_Comida_RetornaPreco3()
    {
        var p = CatalogoFornecedorService.ObterProduto("Bolacha", CatalogoFornecedorService.CategoriaComida);
        p.Should().NotBeNull();
        p!.Preco.Should().Be(3.00m);
    }

    [Fact]
    public void ObterProduto_Pao_Comida_RetornaPreco699()
    {
        var p = CatalogoFornecedorService.ObterProduto("Pão", CatalogoFornecedorService.CategoriaComida);
        p!.Preco.Should().Be(6.99m);
    }

    [Fact]
    public void NormalizarCategoria_Invalida_LancaExcecao()
    {
        var act = () => CatalogoFornecedorService.NormalizarCategoria("Outro");
        act.Should().Throw<ArgumentException>();
    }
}

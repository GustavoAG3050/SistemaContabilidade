using FluentAssertions;
using tcc.cadastro;
using tcc.Services;

namespace tcc.Tests.Unit.Domain;

public class FornecedorTests
{
    [Fact]
    public void Criar_FornecedorValido_NormalizaCategoria()
    {
        var f = new Fornecedor("bebida", "12345678901234", "Rua 1", "11999999999", "a@gmail.com");
        f.TipoCompra.Should().Be(CatalogoFornecedorService.CategoriaBebida);
    }

    [Fact]
    public void Criar_CnpjInvalido_LancaArgumentException()
    {
        var act = () => new Fornecedor("Comida", "123", "Rua 1", "11999999999", "a@gmail.com");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_CategoriaInvalida_LancaArgumentException()
    {
        var act = () => new Fornecedor("outro", "12345678901234", "Rua 1", "11999999999", "a@gmail.com");
        act.Should().Throw<ArgumentException>();
    }
}

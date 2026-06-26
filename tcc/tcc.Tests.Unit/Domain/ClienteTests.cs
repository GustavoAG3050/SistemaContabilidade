using FluentAssertions;
using tcc.cadastro;

namespace tcc.Tests.Unit.Domain;

public class ClienteTests
{
    [Fact]
    public void Criar_ClienteValido_NaoLancaExcecao()
    {
        var cliente = new Cliente("João Silva", "12345678901", "Rua A", "11999999999");
        cliente.Nome.Should().Be("João Silva");
        cliente.IsAtivo.Should().BeTrue();
    }

    [Fact]
    public void Criar_NomeVazio_LancaArgumentException()
    {
        var act = () => new Cliente("", "12345678901", "Rua A", null);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Atualizar_DadosValidos_AtualizaPropriedades()
    {
        var cliente = new Cliente("João", "12345678901", "Rua A", null);
        cliente.Atualizar("Maria", "98765432100", "Rua B", "11888888888");
        cliente.Nome.Should().Be("Maria");
        cliente.Cpf.Should().Be("98765432100");
    }
}

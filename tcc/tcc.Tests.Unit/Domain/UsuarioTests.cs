using FluentAssertions;
using tcc.cadastro;

namespace tcc.Tests.Unit.Domain;

public class UsuarioTests
{
    [Fact]
    public void Criar_UsuarioValido_NaoLancaExcecao()
    {
        var u = new Usuario("Test User", "user@gmail.com", "TestUser", BCrypt.Net.BCrypt.HashPassword("Abc123"));
        u.Email.Should().Be("user@gmail.com");
    }

    [Fact]
    public void ValidarSenhaParaCadastro_SemNumero_Lanca()
    {
        var act = () => Usuario.ValidarSenhaParaCadastro("Abcdef");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ValidarSenhaParaCadastro_SemMaiuscula_Lanca()
    {
        var act = () => Usuario.ValidarSenhaParaCadastro("abc123");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ValidarSenhaParaCadastro_MenosDeSeis_Lanca()
    {
        var act = () => Usuario.ValidarSenhaParaCadastro("Ab1");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ValidarSenhaParaCadastro_Valida_NaoLanca()
    {
        var act = () => Usuario.ValidarSenhaParaCadastro("Abc123");
        act.Should().NotThrow();
    }

    [Fact]
    public void ValidarSenhaParaLogin_Vazia_Lanca()
    {
        var act = () => Usuario.ValidarSenhaParaLogin("");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ValidarSenhaParaLogin_Preenchida_NaoLanca()
    {
        var act = () => Usuario.ValidarSenhaParaLogin("123456");
        act.Should().NotThrow();
    }

    [Fact]
    public void Criar_EmailSemGmail_Lanca()
    {
        var act = () => new Usuario("Test", "user@hotmail.com", "Test", "hash");
        act.Should().Throw<ArgumentException>();
    }
}

namespace tcc.Auditoria;

public sealed class AuditoriaLog
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTime DataHoraUtc { get; private set; } = DateTime.UtcNow;
    public string UsuarioNome { get; private set; } = string.Empty;
    public string UsuarioUsername { get; private set; } = string.Empty;
    public string UsuarioEmail { get; private set; } = string.Empty;
    public string Acao { get; private set; } = string.Empty;
    public string Modulo { get; private set; } = string.Empty;
    public Guid? EntidadeId { get; private set; }
    public string? Detalhes { get; private set; }

    private AuditoriaLog() { }

    public AuditoriaLog(
        string usuarioNome,
        string usuarioUsername,
        string usuarioEmail,
        string acao,
        string modulo,
        Guid? entidadeId = null,
        string? detalhes = null)
    {
        UsuarioNome = usuarioNome;
        UsuarioUsername = usuarioUsername;
        UsuarioEmail = usuarioEmail;
        Acao = acao;
        Modulo = modulo;
        EntidadeId = entidadeId;
        Detalhes = detalhes;
    }
}

public static class AuditoriaAcao
{
    public const string Criar = "Criar";
    public const string Atualizar = "Atualizar";
    public const string Excluir = "Excluir";
    public const string Consultar = "Consultar";
    public const string Login = "Login";
    public const string Register = "Register";
    public const string Exportar = "Exportar";
}

public static class AuditoriaModulo
{
    public const string Auth = "Auth";
    public const string Clientes = "Clientes";
    public const string Funcionarios = "Funcionarios";
    public const string Fornecedores = "Fornecedores";
    public const string Categorias = "Categorias";
    public const string Itens = "Itens";
    public const string Vendas = "Vendas";
    public const string ComprasFornecedor = "ComprasFornecedor";
    public const string Cambio = "Cambio";
    public const string Relatorios = "Relatorios";
}

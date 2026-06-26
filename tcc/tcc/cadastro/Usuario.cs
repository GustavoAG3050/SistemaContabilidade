namespace tcc.cadastro;

public sealed class Usuario
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool IsAtivo { get; private set; } = true;
    public DateTime CriadoEmUtc { get; private set; } = DateTime.UtcNow;

    private Usuario() { }

    public Usuario(string nome, string email, string username, string passwordHash)
    {
        Nome = nome;
        Email = email;
        Username = username;
        PasswordHash = passwordHash;
        Validar();
    }

    public void Desativar() => IsAtivo = false;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Nome) || Nome.Length < 3)
            throw new ArgumentException("Nome obrigatório e deve ter pelo menos 3 caracteres.");

        if (string.IsNullOrWhiteSpace(Email) || Email.Length > 100)
            throw new ArgumentException("Email inválido.");

        if (!Email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Email inválido. Deve terminar em @gmail.com.");

        if (string.IsNullOrWhiteSpace(Username) || Username.Length > 100)
            throw new ArgumentException("Nome de usuário inválido.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(Username, @"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$"))
            throw new ArgumentException("Nome de usuário inválido. Use apenas letras e espaços.");

        if (string.IsNullOrWhiteSpace(PasswordHash))
            throw new ArgumentException("Senha inválida.");
    }


/*Validação da senha para cadastro e login*/
    public static void ValidarSenhaParaCadastro(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new ArgumentException("Senha inválida. Deve ter no mínimo 6 caracteres, incluindo pelo menos 1 número e 1 letra maiúscula.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]"))
            throw new ArgumentException("Senha inválida. Deve ter no mínimo 6 caracteres, incluindo pelo menos 1 número e 1 letra maiúscula.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]"))
            throw new ArgumentException("Senha inválida. Deve ter no mínimo 6 caracteres, incluindo pelo menos 1 número e 1 letra maiúscula.");
    }

    public static void ValidarSenhaParaLogin(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Senha obrigatória.");
    }
}

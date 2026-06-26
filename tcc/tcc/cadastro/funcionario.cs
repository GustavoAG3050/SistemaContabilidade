namespace tcc.cadastro
{
    public sealed class Funcionario
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Nome { get; private set; } = string.Empty;
        public string Cpf { get; private set; } = string.Empty;
        public string Cargo { get; private set; } = string.Empty;
        public string? Telefone { get; private set; }
        public bool IsAtivo { get; private set; } = true;

        public Funcionario() { }

        public Funcionario(string nome, string cpf, string cargo, string? telefone)
        {
            Nome = nome;
            Cpf = cpf;
            Cargo = cargo;
            Telefone = telefone;
            IsAtivo = true;
            Validar();
        }

        public void Atualizar(string nome, string cpf, string cargo, string? telefone)
        {
            Nome = nome;
            Cpf = cpf;
            Cargo = cargo;
            Telefone = telefone;
            Validar();
        }

        public void Desativar()
        {
            IsAtivo = false;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new ArgumentException("O nome é obrigatório.");

            if (Nome.Length < 3)
                throw new ArgumentException("O nome deve ter pelo menos 3 caracteres.");

            if (string.IsNullOrWhiteSpace(Cpf) || Cpf.Length != 11)
                throw new ArgumentException("O CPF deve conter 11 dígitos.");

            if (string.IsNullOrWhiteSpace(Cargo))
                throw new ArgumentException("O cargo é obrigatório.");
        }
    }
}

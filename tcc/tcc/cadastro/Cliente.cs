namespace tcc.cadastro
{
    public sealed class Cliente
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Nome { get; private set; } = string.Empty;
        public string Cpf { get; private set; } = string.Empty;
        public string Endereco { get; private set; } = string.Empty;
        public string? Telefone { get; private set; }
        public bool IsAtivo { get; private set; } = true;

        public Cliente() { }

        public Cliente(string nome, string cpf, string endereco, string? telefone)
        {
            Nome = nome;
            Cpf = cpf;
            Endereco = endereco;
            Telefone = telefone;
            IsAtivo = true;
            Validar();
        }

        public void Atualizar(string nome, string cpf, string endereco, string? telefone)
        {
            Nome = nome;
            Cpf = cpf;
            Endereco = endereco;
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

            if (string.IsNullOrWhiteSpace(Endereco))
                throw new ArgumentException("O endereço é obrigatório.");
        }
    }
}
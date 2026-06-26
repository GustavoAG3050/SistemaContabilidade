namespace tcc.cadastro
{
    public sealed class Categoria
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Nome { get; private set; } = string.Empty;
        public bool IsAtivo { get; private set; } = true;

        public Categoria() { }

        public Categoria(string nome)
        {
            Nome = nome;
            IsAtivo = true;
            Validar();
        }

        public void Atualizar(string nome)
        {
            Nome = nome;
            Validar();
        }

        public void Desativar()
        {
            IsAtivo = false;
        }

        public void Reativar()
        {
            IsAtivo = true;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new ArgumentException("O nome da categoria é obrigatório.");

            if (Nome.Length < 3)
                throw new ArgumentException("O nome deve ter pelo menos 3 caracteres.");

            if (Nome.Length > 100)
                throw new ArgumentException("O nome não pode ter mais de 100 caracteres.");
        }
    }
}

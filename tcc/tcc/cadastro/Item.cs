namespace tcc.cadastro
{
    public sealed class Item
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Nome { get; private set; } = string.Empty;
        public string Descricao { get; private set; } = string.Empty;
        public Guid? CategoryId { get; private set; }
        public decimal ValorUnitario { get; private set; }
        public int QuantidadeEstoque { get; private set; }
        public bool IsAtivo { get; private set; } = true; // Soft delete

        public Item() { }

        public Item(string nome, string descricao, Guid? categoryId, decimal valorUnitario, int quantidadeEstoque)
        {
            Nome = nome;
            Descricao = descricao;
            CategoryId = categoryId;
            ValorUnitario = valorUnitario;
            QuantidadeEstoque = quantidadeEstoque;
            IsAtivo = true;
            Validar();
        }

        public void Atualizar(string nome, string descricao, Guid? categoryId, decimal valorUnitario, int quantidadeEstoque)
        {
            Nome = nome;
            Descricao = descricao;
            CategoryId = categoryId;
            ValorUnitario = valorUnitario;
            QuantidadeEstoque = quantidadeEstoque;
            Validar();
        }

        public void DebitarEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");
            if (QuantidadeEstoque < quantidade)
                throw new InvalidOperationException("Estoque insuficiente.");

            QuantidadeEstoque -= quantidade;
        }

        public void ReporEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");

            QuantidadeEstoque += quantidade;
        }

        public void Desativar()
        {
            IsAtivo = false;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new ArgumentException("O nome do item é obrigatório.");

            if (Nome.Length < 3)
                throw new ArgumentException("O nome deve ter pelo menos 3 caracteres.");

            if (CategoryId == Guid.Empty || CategoryId == null)
                throw new ArgumentException("A categoria do item é obrigatória.");

            if (ValorUnitario < 0)
                throw new ArgumentException("O valor unitário não pode ser negativo.");

            if (ValorUnitario != decimal.Round(ValorUnitario, 2))
                throw new ArgumentException("O valor unitário deve ser um número decimal válido (ex.: 10.50).");

            if (QuantidadeEstoque < 0)
                throw new ArgumentException("A quantidade em estoque não pode ser negativa.");
        }
    }
}

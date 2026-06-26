namespace tcc.movimento
{
    public sealed class CompraFornecedor
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid FornecedorId { get; private set; }
        public Guid ItemId { get; private set; }
        public int Quantidade { get; private set; }
        public DateTime DataCompra { get; private set; }
        public bool IsAtivo { get; private set; } = true;

        public CompraFornecedor() { }

        public CompraFornecedor(Guid fornecedorId, Guid itemId, int quantidade, DateTime dataCompra)
        {
            FornecedorId = fornecedorId;
            ItemId = itemId;
            Quantidade = quantidade;
            DataCompra = dataCompra;
            IsAtivo = true;
            Validar();
        }

        public void Atualizar(Guid fornecedorId, Guid itemId, int quantidade, DateTime dataCompra)
        {
            FornecedorId = fornecedorId;
            ItemId = itemId;
            Quantidade = quantidade;
            DataCompra = dataCompra;
            Validar();
        }

        public void Desativar()
        {
            IsAtivo = false;
        }

        public void Validar()
        {
            if (FornecedorId == Guid.Empty)
                throw new ArgumentException("O fornecedor é obrigatório.");

            if (ItemId == Guid.Empty)
                throw new ArgumentException("O item é obrigatório.");

            if (Quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");

            if (DataCompra == default(DateTime))
                throw new ArgumentException("A data da compra é obrigatória.");

            if (DataCompra > DateTime.UtcNow)
                throw new ArgumentException("A data da compra não pode ser no futuro.");
        }
    }
}

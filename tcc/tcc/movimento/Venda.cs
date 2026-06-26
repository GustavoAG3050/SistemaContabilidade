using tcc.cadastro;

namespace tcc.movimento;

public sealed class Venda
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ClienteId { get; private set; }
    public Cliente? Cliente { get; private set; }

    public Guid FuncionarioId { get; private set; }
    public Funcionario? Funcionario { get; private set; }

    public DateTime DataEmissao { get; private set; } = DateTime.UtcNow;
    public bool IsAtiva { get; private set; } = true;

    public ICollection<ItemVenda> Itens { get; private set; } = new List<ItemVenda>();
    public decimal Total => Itens.Sum(i => i.Total);

    public Venda() { }

    public Venda(Guid clienteId, Guid funcionarioId)
    {
        if (clienteId == Guid.Empty)
            throw new ArgumentException("Cliente inválido.");
        if (funcionarioId == Guid.Empty)
            throw new ArgumentException("Funcionário inválido.");

        ClienteId = clienteId;
        FuncionarioId = funcionarioId;
    }

    public void AdicionarItem(ItemVenda item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item));

        Itens.Add(item);
    }

    public void Cancelar()
    {
        IsAtiva = false;
    }
}

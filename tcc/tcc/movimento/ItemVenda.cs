using System.Text.Json.Serialization;
using tcc.cadastro;

namespace tcc.movimento;

public sealed class ItemVenda
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid VendaId { get; private set; }
    [JsonIgnore]
    public Venda? Venda { get; private set; }

    public Guid ItemId { get; private set; }
    public Item? Item { get; private set; }

    public string NomeProduto { get; private set; } = string.Empty;
    public decimal ValorUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Total => ValorUnitario * Quantidade;

    public ItemVenda() { }

    public ItemVenda(Guid itemId, string nomeProduto, decimal valorUnitario, int quantidade)
    {
        if (itemId == Guid.Empty)
            throw new ArgumentException("Item inválido.");
        if (quantidade <= 0)
            throw new ArgumentException("A quantidade deve ser maior que zero.");
        if (valorUnitario < 0)
            throw new ArgumentException("O valor unitário não pode ser negativo.");

        ItemId = itemId;
        NomeProduto = nomeProduto;
        ValorUnitario = valorUnitario;
        Quantidade = quantidade;
    }
}

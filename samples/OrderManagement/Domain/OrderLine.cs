using Mehedi.Core.SharedKernel;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain;

public sealed class OrderLine : BaseEntity<Guid>
{
    public string Sku { get; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; }
    public Money LineTotal => UnitPrice.Multiply(Quantity);

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed",
        Justification = "Parameterless constructor for ORMs and serializers (e.g. EF Core), which create the entity by reflection.")]
    private OrderLine() : base() { Sku = string.Empty; UnitPrice = new Money(0, "USD"); }

    internal OrderLine(string sku, int quantity, Money unitPrice) : base(Guid.NewGuid())
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(newQuantity));
        Quantity = newQuantity;
    }

    protected override Guid GenerateNewId() => Guid.NewGuid();
}

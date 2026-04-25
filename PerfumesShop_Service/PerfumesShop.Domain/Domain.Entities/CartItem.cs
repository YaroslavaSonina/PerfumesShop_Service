using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class CartItem : Entity<Guid>
{
    public Guid CartId { get; private set; }
    public Guid PerfumeId { get; private set; }
    public Guid VariantId { get; private set; }
    public PerfumeName Name { get; private set; }
    public Volume Volume { get; private set; }
    public Price PriceAtAdd { get; private set; }
    public int Quantity { get; private set; }

    protected CartItem() { }

    public CartItem(
        Guid id,
        Guid cartId,
        Guid perfumeId,
        Guid variantId,
        PerfumeName name,
        Volume volume,
        Price priceAtAdd,
        int quantity) : base(id)
    {
        CartId = cartId;
        PerfumeId = perfumeId;
        VariantId = variantId;
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Volume = volume ?? throw new ArgumentNullValueException(nameof(volume));
        PriceAtAdd = priceAtAdd ?? throw new ArgumentNullValueException(nameof(priceAtAdd));
        Quantity = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
    }

    public bool SetQuantity(int newQuantity)
    {
        if (newQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity must be positive.");
        if (Quantity == newQuantity) return false;
        Quantity = newQuantity;
        return true;
    }

    public bool SetPriceAtAdd(Price newPrice)
    {
        if (newPrice == null) throw new ArgumentNullValueException(nameof(newPrice));
        if (PriceAtAdd == newPrice) return false;
        PriceAtAdd = newPrice;
        return true;
    }

    public override string ToString()
    {
        return $"CartItem {Id} CartId: {CartId} PerfumeId: {PerfumeId} VariantId: {VariantId} Name: {Name} Volume: {Volume}ml Quantity: {Quantity} PriceAtAdd: {PriceAtAdd}";
    }
}
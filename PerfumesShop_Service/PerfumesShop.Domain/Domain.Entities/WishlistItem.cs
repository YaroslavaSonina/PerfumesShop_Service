using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class WishlistItem : Entity<Guid>
{
    public Guid WishlistId { get; private set; }
    public Guid PerfumeId { get; private set; }
    public Guid VariantId { get; private set; }
    public Price PriceAtAdd { get; private set; }

    protected WishlistItem() { }

    public WishlistItem(
        Guid id,
        Guid wishlistId,
        Guid perfumeId,
        Guid variantId,
        Price priceAtAdd) : base(id)
    {
        WishlistId = wishlistId;
        PerfumeId = perfumeId;
        VariantId = variantId;
        PriceAtAdd = priceAtAdd ?? throw new ArgumentNullValueException(nameof(priceAtAdd));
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
        return $"WishlistItem {Id} WishlistId: {WishlistId} PerfumeId: {PerfumeId} VariantId: {VariantId} PriceAtAdd: {PriceAtAdd}";
    }
}
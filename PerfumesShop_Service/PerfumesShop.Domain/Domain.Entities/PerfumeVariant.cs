using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class PerfumeVariant : Entity<Guid>
{
    public Guid PerfumeId { get; private set; }
    public Volume Volume { get; private set; }
    public Price Price { get; private set; }
    public Sku Sku { get; private set; }
    public int QuantityInStock { get; private set; }

    protected PerfumeVariant() { }

    public PerfumeVariant(
        Guid id,
        Guid perfumeId,
        Volume volume,
        Price price,
        Sku sku,
        int quantityInStock) : base(id)
    {
        PerfumeId = perfumeId;
        Volume = volume ?? throw new ArgumentNullValueException(nameof(volume));
        Price = price ?? throw new ArgumentNullValueException(nameof(price));
        Sku = sku ?? throw new ArgumentNullValueException(nameof(sku));
        QuantityInStock = quantityInStock >= 0
            ? quantityInStock
            : throw new ArgumentOutOfRangeException(nameof(quantityInStock), "Quantity in stock cannot be negative.");
    }

    public bool SetPrice(Price newPrice)
    {
        if (newPrice == null) throw new ArgumentNullValueException(nameof(newPrice));
        if (Price == newPrice) return false;
        Price = newPrice;
        return true;
    }

    public bool SetSku(Sku newSku)
    {
        if (newSku == null) throw new ArgumentNullValueException(nameof(newSku));
        if (Sku == newSku) return false;
        Sku = newSku;
        return true;
    }

    public bool SetQuantityInStock(int newQuantity)
    {
        if (newQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity in stock cannot be negative.");
        if (QuantityInStock == newQuantity) return false;
        QuantityInStock = newQuantity;
        return true;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        if (QuantityInStock < quantity)
            throw new InsufficientStockException(Id, quantity, QuantityInStock);
        QuantityInStock -= quantity;
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        QuantityInStock += quantity;
    }

    public override string ToString()
    {
        return $"PerfumeVariant {Id} PerfumeId: {PerfumeId} Volume: {Volume}ml Price: {Price} SKU: {Sku} Stock: {QuantityInStock}";
    }
}
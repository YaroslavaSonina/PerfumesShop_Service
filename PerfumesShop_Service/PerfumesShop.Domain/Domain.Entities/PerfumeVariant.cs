using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class PerfumeVariant
{
    public Guid Id { get; private set; }
    public Guid PerfumeId { get; private set; }
    public int VolumeMl { get; private set; }
    public decimal Price { get; private set; }
    public int QuantityInStock { get; private set; }
    public Sku Sku { get; private set; }  // добавил SKU

    public Perfume Perfume { get; private set; }

    private PerfumeVariant() { }

    public PerfumeVariant(
        Guid perfumeId,
        int volumeMl,
        decimal price,
        int quantityInStock,
        Sku sku)
    {
        Id = Guid.NewGuid();
        PerfumeId = perfumeId;
        SetVolumeMl(volumeMl);
        SetPrice(price);
        SetQuantityInStock(quantityInStock);
        Sku = sku;
    }

    public void SetVolumeMl(int volumeMl)
    {
        if (volumeMl <= 0)
            throw new ArgumentException("Объем должен быть больше нуля");
        VolumeMl = volumeMl;
    }

    public void SetPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("Цена должна быть больше нуля");
        Price = price;
    }

    public void SetQuantityInStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Количество на складе не может быть отрицательным");
        QuantityInStock = quantity;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля");
        if (QuantityInStock - quantity < 0)
            throw new InvalidOperationException("Недостаточно товара на складе");
        QuantityInStock -= quantity;
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля");
        QuantityInStock += quantity;
    }

    public bool IsInStock() => QuantityInStock > 0;

    public override string ToString()
    {
        return $"PerfumeVariant [Id: {Id}, PerfumeId: {PerfumeId}, Volume: {VolumeMl}ml, Price: {Price}, Sku: {Sku}, InStock: {QuantityInStock}]";
    }
}
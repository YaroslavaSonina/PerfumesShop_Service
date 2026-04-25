namespace PerfumesShop.Domain.Exceptions;

public class InsufficientStockException(Guid variantId, int requested, int available)
    : InvalidOperationException($"Insufficient stock for variant '{variantId}'. Requested: {requested}, Available: {available}.")
{
    public Guid VariantId => variantId;
    public int Requested => requested;
    public int Available => available;
}
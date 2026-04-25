using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Entities;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class Cart : Entity<Guid>
{
    private readonly ICollection<CartItem> _items = [];

    public User User { get; private set; }
    public IReadOnlyCollection<CartItem> Items => _items.ToList().AsReadOnly();

    protected Cart() { }

    public Cart(Guid id, User user) : base(id)
    {
        User = user ?? throw new ArgumentNullValueException(nameof(user));
    }

    public CartItem AddItem(Perfume perfume, PerfumeVariant variant, int quantity)
    {
        if (perfume == null) throw new ArgumentNullValueException(nameof(perfume));
        if (variant == null) throw new ArgumentNullValueException(nameof(variant));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        if (!perfume.IsActive) throw new InactivePerfumeException(perfume.Id);

        var existingItem = _items.FirstOrDefault(i => i.PerfumeId == perfume.Id && i.VariantId == variant.Id);
        if (existingItem != null)
            throw new PerfumeAlreadyInCartException(perfume.Id, variant.Id, this);

        if (variant.QuantityInStock < quantity)
            throw new InsufficientStockException(variant.Id, quantity, variant.QuantityInStock);

        var item = new CartItem(Guid.NewGuid(), Id, perfume.Id, variant.Id, perfume.Name, variant.Volume, variant.Price, quantity);
        _items.Add(item);
        return item;
    }

    public bool UpdateItemQuantity(Guid itemId, int newQuantity)
    {
        if (newQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity must be positive.");
        var item = _items.FirstOrDefault(i => i.Id == itemId)
                   ?? throw new CartItemNotFoundException(itemId, this);
        return item.SetQuantity(newQuantity);
    }

    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId)
                   ?? throw new CartItemNotFoundException(itemId, this);
        _items.Remove(item);
    }

    public void Clear()
    {
        _items.Clear();
    }

    public override string ToString()
    {
        return $"Cart {Id} UserId: {User.Id} ItemsCount: {_items.Count}";
    }
}
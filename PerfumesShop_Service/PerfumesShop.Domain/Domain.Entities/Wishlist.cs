using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;

namespace PerfumesShop.Domain.Entities;

public class Wishlist : Entity<Guid>
{
    private readonly ICollection<WishlistItem> _items = [];

    public User User { get; private set; }
    public IReadOnlyCollection<WishlistItem> Items => _items.ToList().AsReadOnly();

    protected Wishlist() { }

    public Wishlist(Guid id, User user) : base(id)
    {
        User = user ?? throw new ArgumentNullValueException(nameof(user));
    }

    public WishlistItem AddItem(Perfume perfume, PerfumeVariant variant)
    {
        if (perfume == null) throw new ArgumentNullValueException(nameof(perfume));
        if (variant == null) throw new ArgumentNullValueException(nameof(variant));
        if (!perfume.IsActive) throw new InactivePerfumeException(perfume.Id);
        if (_items.Any(i => i.PerfumeId == perfume.Id && i.VariantId == variant.Id))
            throw new PerfumeAlreadyInWishlistException(perfume.Id, this);

        var item = new WishlistItem(Guid.NewGuid(), Id, perfume.Id, variant.Id, variant.Price);
        _items.Add(item);
        return item;
    }

    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId)
                   ?? throw new WishlistItemNotFoundException(itemId, this);
        _items.Remove(item);
    }

    public void Clear()
    {
        _items.Clear();
    }

    public override string ToString()
    {
        return $"Wishlist {Id} UserId: {User.Id} ItemsCount: {_items.Count}";
    }
}
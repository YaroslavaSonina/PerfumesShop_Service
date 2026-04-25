using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;

namespace PerfumesShop.Domain.Entities;

public class User : Entity<Guid>
{
    public string Username { get; private set; }
    public Guid? WishlistId { get; private set; }
    public Guid? CartId { get; private set; }

    protected User() { }

    public User(Guid id, string username) : base(id)
    {
        Username = username ?? throw new ArgumentNullValueException(nameof(username));
    }

    public bool ChangeUsername(string newUsername)
    {
        if (newUsername == null) throw new ArgumentNullValueException(nameof(newUsername));
        if (string.IsNullOrWhiteSpace(newUsername)) throw new ArgumentException("Username cannot be empty or whitespace.", nameof(newUsername));
        if (Username == newUsername) return false;
        Username = newUsername;
        return true;
    }

    public void SetWishlistId(Guid wishlistId)
    {
        WishlistId = wishlistId;
    }

    public void SetCartId(Guid cartId)
    {
        CartId = cartId;
    }

    public override string ToString()
    {
        return $"User {Id} Username: {Username}";
    }
}
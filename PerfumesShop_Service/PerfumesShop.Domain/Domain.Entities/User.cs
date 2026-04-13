using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public Nickname Nickname { get; private set; }  // было string
    public Guid? WishlistId { get; private set; }
    public Guid? CartId { get; private set; }

    public Wishlist Wishlist { get; private set; }
    public Cart Cart { get; private set; }

    private User() { }

    public User(Nickname nickname)  // вместо string nickname
    {
        Id = Guid.NewGuid();
        Nickname = nickname;
    }

    public void UpdateNickname(Nickname nickname) => Nickname = nickname;

    public void CreateCart()
    {
        var cart = new Cart(Id);
        Cart = cart;
        CartId = cart.Id;
    }

    public void CreateWishlist()
    {
        var wishlist = new Wishlist(Id);
        Wishlist = wishlist;
        WishlistId = wishlist.Id;
    }

    public override string ToString()
    {
        return $"User [Id: {Id}, Nickname: {Nickname}]";
    }
}
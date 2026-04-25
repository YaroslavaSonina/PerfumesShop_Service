using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class AnotherUserDeleteWishlistException(User user, Wishlist wishlist)
    : InvalidOperationException($"The user '{user.Id}' can't delete the wishlist owned by user '{wishlist.User.Id}'.")
{
    public User User => user;
    public Wishlist Wishlist => wishlist;
}
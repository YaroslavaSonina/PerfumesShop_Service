using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class WishlistItemNotFoundException(Guid itemId, Wishlist wishlist)
    : InvalidOperationException($"The item with id '{itemId}' was not found in the wishlist of user '{wishlist.User.Id}'.")
{
    public Guid ItemId => itemId;
    public Wishlist Wishlist => wishlist;
}
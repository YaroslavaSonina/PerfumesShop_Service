using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class WishlistItemNotBelongWishlistException(WishlistItem wishlistItem, Wishlist wishlist)
    : InvalidOperationException($"The wishlist item {wishlistItem.Id} is not in the wishlist (wishlist id = {wishlist.Id}).")
{
    public WishlistItem WishlistItem => wishlistItem;
    public Wishlist Wishlist => wishlist;
}
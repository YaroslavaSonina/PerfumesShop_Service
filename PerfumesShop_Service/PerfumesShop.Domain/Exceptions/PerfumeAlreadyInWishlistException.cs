using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class PerfumeAlreadyInWishlistException(Guid perfumeId, Wishlist wishlist)
    : InvalidOperationException($"The perfume with id '{perfumeId}' is already in the wishlist (wishlist id = {wishlist.Id}).")
{
    public Guid PerfumeId => perfumeId;
    public Wishlist Wishlist => wishlist;
}
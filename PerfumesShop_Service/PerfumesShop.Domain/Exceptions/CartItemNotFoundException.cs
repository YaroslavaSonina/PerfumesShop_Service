using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class CartItemNotFoundException(Guid itemId, Cart cart)
    : InvalidOperationException($"The item with id '{itemId}' was not found in the cart of user '{cart.User.Id}'.")
{
    public Guid ItemId => itemId;
    public Cart Cart => cart;
}
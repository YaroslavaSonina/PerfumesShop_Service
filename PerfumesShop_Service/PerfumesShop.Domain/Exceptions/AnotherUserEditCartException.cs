using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class AnotherUserEditCartException(User user, Cart cart)
    : InvalidOperationException($"The user '{user.Id}' can't edit the cart owned by user '{cart.User.Id}'.")
{
    public User User => user;
    public Cart Cart => cart;
}
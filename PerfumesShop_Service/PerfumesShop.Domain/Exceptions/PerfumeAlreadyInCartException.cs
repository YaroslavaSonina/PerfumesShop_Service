using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class PerfumeAlreadyInCartException(Guid perfumeId, Guid variantId, Cart cart)
    : InvalidOperationException($"The perfume variant with perfume id '{perfumeId}' and variant id '{variantId}' is already in the cart (cart id = {cart.Id}).")
{
    public Guid PerfumeId => perfumeId;
    public Guid VariantId => variantId;
    public Cart Cart => cart;
}
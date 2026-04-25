namespace PerfumesShop.Domain.Exceptions;

public class InactivePerfumeException(Guid perfumeId)
    : InvalidOperationException($"The perfume with id '{perfumeId}' is inactive and cannot be added to cart or wishlist.")
{
    public Guid PerfumeId => perfumeId;
}
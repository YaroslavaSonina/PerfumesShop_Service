using PerfumesShop.Domain.Entities;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Exceptions;

public class VariantAlreadyExistsException(Volume volume, Perfume perfume)
    : InvalidOperationException($"A variant with volume {volume.Value}ml already exists for perfume '{perfume.Name}' (perfume id = {perfume.Id}).")
{
    public Volume Volume => volume;
    public Perfume Perfume => perfume;
}
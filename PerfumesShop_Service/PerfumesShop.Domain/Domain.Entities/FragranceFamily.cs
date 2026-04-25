using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class FragranceFamily : Entity<Guid>
{
    public PerfumeName Name { get; private set; }

    protected FragranceFamily() { }

    public FragranceFamily(Guid id, PerfumeName name) : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
    }

    public override string ToString()
    {
        return $"FragranceFamily {Id} Name: {Name}";
    }
}
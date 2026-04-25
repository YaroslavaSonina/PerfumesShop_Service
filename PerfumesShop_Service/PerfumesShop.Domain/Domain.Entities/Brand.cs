using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class Brand : Entity<Guid>
{
    public BrandName Name { get; private set; }
    public LogoUrl LogoUrl { get; private set; }
    public DescriptionText Description { get; private set; }

    protected Brand() { }

    public Brand(Guid id, BrandName name, LogoUrl logoUrl, DescriptionText description) : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        LogoUrl = logoUrl ?? throw new ArgumentNullValueException(nameof(logoUrl));
        Description = description ?? throw new ArgumentNullValueException(nameof(description));
    }

    public override string ToString()
    {
        return $"Brand {Id} Name: {Name}";
    }
}
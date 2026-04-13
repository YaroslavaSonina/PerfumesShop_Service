using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class FragranceFamily
{
    public Guid Id { get; private set; }
    public BrandName Name { get; private set; }           // было string
    public LogoUrl LogoUrl { get; private set; }         // было string
    public Description Description { get; private set; }  // было string

    private readonly List<Perfume> _perfumes = new();
    public IReadOnlyCollection<Perfume> Perfumes => _perfumes.AsReadOnly();

    private FragranceFamily() { }

    public FragranceFamily(BrandName name, LogoUrl logoUrl, Description description)
    {
        Id = Guid.NewGuid();
        Name = name;
        LogoUrl = logoUrl;
        Description = description;
    }

    public void UpdateName(BrandName name) => Name = name;
    public void UpdateLogo(LogoUrl logoUrl) => LogoUrl = logoUrl;
    public void UpdateDescription(Description description) => Description = description;

    public void AddPerfume(Perfume perfume)
    {
        _perfumes.Add(perfume);
    }

    public override string ToString()
    {
        return $"FragranceFamily [Id: {Id}, Name: {Name}]";
    }
}
using PerfumesShop.Domain.Enums;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class Perfume
{
    public Guid Id { get; private set; }
    public Guid BrandId { get; private set; }
    public Guid FamilyId { get; private set; }
    public PerfumeName Name { get; private set; }           
    public Description Description { get; private set; }   
    public TopNotes TopNotes { get; private set; }          
    public HeartNotes HeartNotes { get; private set; }   
    public BaseNotes BaseNotes { get; private set; }       
    public Longevity Longevity { get; private set; }
    public MainImageUrl MainImageUrl { get; private set; } 
    public bool IsActive { get; private set; }

    public FragranceFamily Family { get; private set; }
    private readonly List<PerfumeVariant> _variants = new();
    public IReadOnlyCollection<PerfumeVariant> Variants => _variants.AsReadOnly();

    private Perfume() { }

    public Perfume(
        Guid brandId,
        Guid familyId,
        PerfumeName name,
        Description description,
        TopNotes topNotes,
        HeartNotes heartNotes,
        BaseNotes baseNotes,
        Longevity longevity,
        MainImageUrl mainImageUrl)
    {
        Id = Guid.NewGuid();
        BrandId = brandId;
        FamilyId = familyId;
        Name = name;
        Description = description;
        TopNotes = topNotes;
        HeartNotes = heartNotes;
        BaseNotes = baseNotes;
        Longevity = longevity;
        MainImageUrl = mainImageUrl;
        IsActive = true;
    }

    public void UpdateName(PerfumeName name) => Name = name;
    public void UpdateDescription(Description description) => Description = description;
    public void UpdateTopNotes(TopNotes topNotes) => TopNotes = topNotes;
    public void UpdateHeartNotes(HeartNotes heartNotes) => HeartNotes = heartNotes;
    public void UpdateBaseNotes(BaseNotes baseNotes) => BaseNotes = baseNotes;
    public void UpdateMainImage(MainImageUrl mainImageUrl) => MainImageUrl = mainImageUrl;

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void AddVariant(PerfumeVariant variant)
    {
        _variants.Add(variant);
    }

    public List<int> GetAvailableVolumes()
    {
        return _variants.Where(v => v.QuantityInStock > 0)
                       .Select(v => v.VolumeMl)
                       .Distinct()
                       .OrderBy(v => v)
                       .ToList();
    }

    public PerfumeVariant? GetVariantByVolume(int volumeMl)
    {
        return _variants.FirstOrDefault(v => v.VolumeMl == volumeMl);
    }

    public decimal GetPriceForVolume(int volumeMl)
    {
        var variant = _variants.FirstOrDefault(v => v.VolumeMl == volumeMl);
        return variant?.Price ?? 0;
    }

    public bool IsVolumeAvailable(int volumeMl)
    {
        var variant = _variants.FirstOrDefault(v => v.VolumeMl == volumeMl);
        return variant != null && variant.QuantityInStock > 0;
    }

    public override string ToString()
    {
        return $"Perfume [Id: {Id}, Name: {Name}, BrandId: {BrandId}, FamilyId: {FamilyId}, Longevity: {Longevity}]";
    }
}
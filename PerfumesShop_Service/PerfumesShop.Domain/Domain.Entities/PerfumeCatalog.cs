using PerfumesShop.Domain.Enums;

namespace PerfumesShop.Domain.Entities;

public class PerfumeCatalog
{
    private readonly List<Perfume> _perfumes = new();
    public IReadOnlyCollection<Perfume> Perfumes => _perfumes.AsReadOnly();

    public void AddPerfume(Perfume perfume)
    {
        _perfumes.Add(perfume);
    }

    public void RemovePerfume(Guid perfumeId)
    {
        var perfume = _perfumes.FirstOrDefault(p => p.Id == perfumeId);
        if (perfume != null)
            _perfumes.Remove(perfume);
    }

    public Perfume? GetPerfumeById(Guid perfumeId)
    {
        return _perfumes.FirstOrDefault(p => p.Id == perfumeId);
    }

    public List<Perfume> GetAllPerfumes()
    {
        return _perfumes.ToList();
    }

    public List<Perfume> FilterByBrand(Guid brandId)
    {
        return _perfumes.Where(p => p.BrandId == brandId).ToList();
    }

    public List<Perfume> FilterByFamily(Guid familyId)
    {
        return _perfumes.Where(p => p.FamilyId == familyId).ToList();
    }

    public List<Perfume> FilterByPriceRange(decimal minPrice, decimal maxPrice)
    {
        return _perfumes.Where(p => p.Variants.Any(v => v.Price >= minPrice && v.Price <= maxPrice)).ToList();
    }

    public List<Perfume> FilterByVolume(int volumeMl)
    {
        return _perfumes.Where(p => p.Variants.Any(v => v.VolumeMl == volumeMl)).ToList();
    }

    public List<Perfume> FilterByLongevity(Longevity longevity)
    {
        return _perfumes.Where(p => p.Longevity == longevity).ToList();
    }
}
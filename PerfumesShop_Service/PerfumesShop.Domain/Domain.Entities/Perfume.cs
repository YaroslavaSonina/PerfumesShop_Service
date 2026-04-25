using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Enums;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class Perfume : Entity<Guid>
{
    private readonly ICollection<PerfumeVariant> _variants = [];
    private readonly ICollection<Note> _notes = [];

    public Guid BrandId { get; private set; }
    public Guid FamilyId { get; private set; }
    public PerfumeName Name { get; private set; }
    public DescriptionText Description { get; private set; }
    public DescriptionText TopNotes { get; private set; }
    public DescriptionText HeartNotes { get; private set; }
    public DescriptionText BaseNotes { get; private set; }
    public Longevity Longevity { get; private set; }
    public LogoUrl MainImageUrl { get; private set; }
    public bool IsActive { get; private set; }

    public IReadOnlyCollection<PerfumeVariant> Variants => _variants.ToList().AsReadOnly();
    public IReadOnlyCollection<Note> Notes => _notes.ToList().AsReadOnly();

    protected Perfume() { }

    public Perfume(
        Guid id,
        Guid brandId,
        Guid familyId,
        PerfumeName name,
        DescriptionText description,
        Longevity longevity,
        LogoUrl mainImageUrl,
        bool isActive = true) : base(id)
    {
        BrandId = brandId;
        FamilyId = familyId;
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Description = description ?? throw new ArgumentNullValueException(nameof(description));
        TopNotes = new DescriptionText(string.Empty);
        HeartNotes = new DescriptionText(string.Empty);
        BaseNotes = new DescriptionText(string.Empty);
        Longevity = longevity;
        MainImageUrl = mainImageUrl ?? throw new ArgumentNullValueException(nameof(mainImageUrl));
        IsActive = isActive;
    }

    public bool SetActive(bool isActive)
    {
        if (IsActive == isActive) return false;
        IsActive = isActive;
        return true;
    }

    public void AddVariant(PerfumeVariant variant)
    {
        if (variant == null) throw new ArgumentNullValueException(nameof(variant));
        if (_variants.Any(v => v.Volume == variant.Volume))
            throw new VariantAlreadyExistsException(variant.Volume, this);
        _variants.Add(variant);
    }

    public void RemoveVariant(Guid variantId)
    {
        var variant = _variants.FirstOrDefault(v => v.Id == variantId)
                      ?? throw new InvalidOperationException($"Variant with id '{variantId}' not found in perfume '{Name}'.");
        _variants.Remove(variant);
    }

    public void AddNote(Note note)
    {
        if (note == null) throw new ArgumentNullValueException(nameof(note));
        if (_notes.Any(n => n.Id == note.Id))
            throw new NoteAlreadyAddedException(note.Id, this);
        _notes.Add(note);
    }

    public void RemoveNote(Guid noteId)
    {
        var note = _notes.FirstOrDefault(n => n.Id == noteId)
                   ?? throw new InvalidOperationException($"Note with id '{noteId}' not found in perfume '{Name}'.");
        _notes.Remove(note);
    }

    public override string ToString()
    {
        return $"Perfume {Id} Name: {Name} BrandId: {BrandId} FamilyId: {FamilyId} Active: {IsActive}";
    }
}
using Domain.Enums;

namespace Domain.Entities
{
    public class Perfume
    {
        public Guid Id { get; private set; }
        public Guid BrandId { get; private set; }
        public Guid FamilyId { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string TopNotes { get; private set; }      // Верхние ноты
        public string HeartNotes { get; private set; }    // Средние ноты
        public string BaseNotes { get; private set; }     // Базовые ноты
        public Longevity Longevity { get; private set; }
        public string MainImageUrl { get; private set; }
        public bool IsActive { get; private set; }

        // Навигационные свойства
        public FragranceFamily Family { get; private set; }
        private readonly List<PerfumeVariant> _variants = new();
        public IReadOnlyCollection<PerfumeVariant> Variants => _variants.AsReadOnly();

        private Perfume() { }

        public Perfume(
            Guid brandId,
            Guid familyId,
            string name,
            string description,
            string topNotes,
            string heartNotes,
            string baseNotes,
            Longevity longevity,
            string mainImageUrl)
        {
            Id = Guid.NewGuid();
            BrandId = brandId;
            FamilyId = familyId;
            SetName(name);
            SetDescription(description);
            SetTopNotes(topNotes);
            SetHeartNotes(heartNotes);
            SetBaseNotes(baseNotes);
            Longevity = longevity;
            SetMainImageUrl(mainImageUrl);
            IsActive = true;
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название парфюма не может быть пустым");
            Name = name;
        }

        public void SetDescription(string description)
        {
            Description = description ?? string.Empty;
        }

        public void SetTopNotes(string topNotes)
        {
            TopNotes = topNotes ?? string.Empty;
        }

        public void SetHeartNotes(string heartNotes)
        {
            HeartNotes = heartNotes ?? string.Empty;
        }

        public void SetBaseNotes(string baseNotes)
        {
            BaseNotes = baseNotes ?? string.Empty;
        }

        public void SetMainImageUrl(string mainImageUrl)
        {
            if (string.IsNullOrWhiteSpace(mainImageUrl))
                throw new ArgumentException("URL изображения не может быть пустым");
            MainImageUrl = mainImageUrl;
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;

        public void AddVariant(PerfumeVariant variant)
        {
            _variants.Add(variant);
        }

        public override string ToString()
        {
            return $"Perfume [Id: {Id}, Name: {Name}, BrandId: {BrandId}, FamilyId: {FamilyId}, Longevity: {Longevity}]";
        }
    }
}
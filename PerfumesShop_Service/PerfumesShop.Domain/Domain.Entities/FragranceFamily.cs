namespace Domain.Entities
{
    public class FragranceFamily
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        private readonly List<Perfume> _perfumes = new();
        public IReadOnlyCollection<Perfume> Perfumes => _perfumes.AsReadOnly();

        private FragranceFamily() { }

        public FragranceFamily(string name)
        {
            Id = Guid.NewGuid();
            SetName(name);
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название семейства не может быть пустым");
            Name = name;
        }

        public void AddPerfume(Perfume perfume)
        {
            _perfumes.Add(perfume);
        }

        public override string ToString()
        {
            return $"FragranceFamily [Id: {Id}, Name: {Name}]";
        }
    }
}
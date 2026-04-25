using PerfumesShop.Domain.Base;
using PerfumesShop.Domain.Enums;
using PerfumesShop.Domain.Exceptions;
using PerfumesShop.ValueObject;

namespace PerfumesShop.Domain.Entities;

public class Note : Entity<Guid>
{
    public PerfumeName Name { get; private set; }
    public NoteType Type { get; private set; }

    protected Note() { }

    public Note(Guid id, PerfumeName name, NoteType type) : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Type = type;
    }

    public override string ToString()
    {
        return $"Note {Id} Name: {Name} Type: {Type}";
    }
}
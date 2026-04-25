using PerfumesShop.Domain.Entities;

namespace PerfumesShop.Domain.Exceptions;

public class NoteAlreadyAddedException(Guid noteId, Perfume perfume)
    : InvalidOperationException($"The note with id '{noteId}' is already added to perfume '{perfume.Name}' (perfume id = {perfume.Id}).")
{
    public Guid NoteId => noteId;
    public Perfume Perfume => perfume;
}
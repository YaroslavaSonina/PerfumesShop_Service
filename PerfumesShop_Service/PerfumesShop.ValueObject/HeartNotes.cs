using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class HeartNotes(string? value) : ValueObject<string>(new HeartNotesValidator(), value ?? string.Empty);
using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class TopNotes(string? value) : ValueObject<string>(new TopNotesValidator(), value ?? string.Empty);
using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class BaseNotes(string? value) : ValueObject<string>(new BaseNotesValidator(), value ?? string.Empty);
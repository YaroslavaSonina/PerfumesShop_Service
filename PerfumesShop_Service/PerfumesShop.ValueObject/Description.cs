using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class Description(string? value) : ValueObject<string>(new DescriptionValidator(), value ?? string.Empty);
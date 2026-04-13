using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Exceptions;

namespace PerfumesShop.ValueObject.Validators;

public class DescriptionValidator : IValidator<string>
{
    public static int MaxLength => 2000;

    public void Validate(string value)
    {
        if (value != null && value.Length > MaxLength)
            throw new ArgumentLongValueException(nameof(value), value, MaxLength);
    }
}
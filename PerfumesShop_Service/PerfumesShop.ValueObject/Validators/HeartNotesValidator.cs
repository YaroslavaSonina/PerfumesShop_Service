using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Exceptions;

namespace PerfumesShop.ValueObject.Validators;

public class HeartNotesValidator : IValidator<string>
{
    public static int MaxLength => 500;

    public void Validate(string value)
    {
        if (value != null && value.Length > MaxLength)
            throw new ArgumentLongValueException(nameof(value), value, MaxLength);
    }
}
using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Exceptions;

namespace PerfumesShop.ValueObject.Validators;

public class MainImageUrlValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));

        if (!Uri.IsWellFormedUriString(value, UriKind.Absolute))
            throw new FormatException($"The \"{nameof(value)}\" is not a valid URL");
    }
}
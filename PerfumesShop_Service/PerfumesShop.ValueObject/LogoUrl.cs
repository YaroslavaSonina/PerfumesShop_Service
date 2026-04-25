using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Exceptions;

namespace PerfumesShop.ValueObject;

public class LogoUrl : ValueObject<string>
{
    public LogoUrl(string url) : base(new LogoUrlValidator(), url) { }

    private class LogoUrlValidator : IValidator<string>
    {
        public void Validate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullOrWhiteSpaceException(nameof(value));
        }
    }
}
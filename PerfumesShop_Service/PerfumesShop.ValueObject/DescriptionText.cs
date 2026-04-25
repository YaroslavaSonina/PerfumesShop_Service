using PerfumesShop.ValueObject.Base;

namespace PerfumesShop.ValueObject;

public class DescriptionText : ValueObject<string>
{
    public DescriptionText(string text) : base(new DescriptionTextValidator(), text) { }

    private class DescriptionTextValidator : IValidator<string>
    {
        public void Validate(string value)
        {
        }
    }
}
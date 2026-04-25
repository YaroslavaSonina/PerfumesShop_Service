using PerfumesShop.ValueObject.Base;

namespace PerfumesShop.ValueObject;

public class Volume : ValueObject<int>
{
    public Volume(int ml) : base(new VolumeValidator(), ml) { }

    private class VolumeValidator : IValidator<int>
    {
        public void Validate(int value)
        {
            if (value <= 0)
                throw new ArgumentException($"Volume must be positive. Provided value: {value}", nameof(value));
        }
    }
}
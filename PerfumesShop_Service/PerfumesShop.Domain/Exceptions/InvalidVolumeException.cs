namespace PerfumesShop.Domain.Exceptions;

public class InvalidVolumeException(int volume)
    : ArgumentException($"The volume {volume}ml is not available for this perfume variant.")
{
    public int Volume => volume;
}
namespace PerfumesShop.ValueObject.Exceptions;

public class ArgumentNegativeOrZeroValueException(string paramName, decimal value)
    : ArgumentOutOfRangeException(paramName, $"Argument \"{paramName}\" must be a positive number. Provided value: {value}")
{
    public decimal Value => value;
}
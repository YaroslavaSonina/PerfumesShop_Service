using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class Price(decimal amount) : ValueObject<decimal>(new PriceValidator(), amount);
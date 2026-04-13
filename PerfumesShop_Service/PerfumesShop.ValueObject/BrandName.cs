using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class BrandName(string value) : ValueObject<string>(new BrandNameValidator(), value);
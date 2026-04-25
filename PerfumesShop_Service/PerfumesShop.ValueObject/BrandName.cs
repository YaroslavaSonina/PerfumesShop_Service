using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class BrandName(string name) : ValueObject<string>(new BrandNameValidator(), name);
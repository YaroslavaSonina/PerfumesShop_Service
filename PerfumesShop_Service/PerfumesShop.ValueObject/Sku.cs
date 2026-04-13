using PerfumesShop.ValueObject.Base;
using PerfumesShop.ValueObject.Validators;

namespace PerfumesShop.ValueObject;

public class Sku(string value) : ValueObject<string>(new SkuValidator(), value);